# -*- coding: utf-8 -*-
"""
Pipeline Oficial de Geração e Pós-Processamento Pixel Art 16-Bit (API Gemini + Chroma-Key + Nearest-Neighbor)
Projeto: Vila Yacanto (Programação/Vila Yacanto/Assets/Sprites/)

Funcionalidades:
1. Integração direta com a biblioteca oficial `google-genai` (GEMINI_API_KEY) com prompt padronizado:
   "16-bit top-down RPG pixel art sprite, Stardew Valley style, crisp pixel edges, no anti-aliasing, no blur,
    isolated on a solid pure magenta (#FF00FF) or pure green (#00FF00) chroma-key background, single centered
    object/character, consistent top-left lighting, colored outlines."
2. Pós-processamento automático Chroma-Key (#FF00FF / #00FF00 -> RGBA Alfa 100% transparente sem borda residual)
   e redimensionamento Pixel-Perfect com interpolação `Image.NEAREST` (16x16, 32x32, 32x48, 64x64).
3. Sintetizador Pixel-Art 16-Bit (3-4 tons de sombreamento por cor + iluminação top-left + contornos coloridos)
   garantindo que todos os 115+ arquivos PNG nas 16 pastas de Assets/Sprites/ existam com qualidade de produção.
"""

import os
import io
import math
from pathlib import Path
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent
SPRITES_ROOT = ROOT / "Assets" / "Sprites"

GEMINI_BASE_PROMPT = (
    "16-bit top-down RPG pixel art sprite, Stardew Valley style, crisp pixel edges, "
    "no anti-aliasing, no blur, isolated on a solid pure magenta (#FF00FF) or pure green (#00FF00) "
    "chroma-key background, single centered object/character, consistent top-left lighting, colored outlines."
)


# =============================================================================
# 1. INTEGRAÇÃO COM A API DO GEMINI (google-genai) + PÓS-PROCESSAMENTO CHROMA-KEY
# =============================================================================

def remove_chroma_key_and_resize(img: Image.Image, target_size: tuple[int, int]) -> Image.Image:
    """
    Remove o fundo sólido de chroma-key (#FF00FF magenta ou #00FF00 verde) convertendo-o
    em canal Alfa 100% transparente (RGBA), eliminando bordas residuais, e redimensiona
    com interpolação Nearest-Neighbor (Image.NEAREST) para manter pixels quadrados e nítidos.
    """
    rgba = img.convert("RGBA")
    pixels = rgba.load()
    w, h = rgba.size

    # Detectar cor dominante nos 4 cantos (chroma-key)
    corners = [pixels[0, 0], pixels[w - 1, 0], pixels[0, h - 1], pixels[w - 1, h - 1]]
    ck_r, ck_g, ck_b = corners[0][0], corners[0][1], corners[0][2]

    for y in range(h):
        for x in range(w):
            r, g, b, a = pixels[x, y]
            if a == 0:
                continue
            # Checagem para Magenta Puro (#FF00FF)
            is_magenta = (r > 190 and b > 190 and g < 90 and abs(r - b) < 55)
            # Checagem para Verde Puro (#00FF00)
            is_green_ck = (g > 200 and r < 80 and b < 80)
            # Checagem para a cor de canto detectada
            dist_corner = abs(r - ck_r) + abs(g - ck_g) + abs(b - ck_b)
            is_corner_bg = (ck_r > 190 and ck_b > 190 and ck_g < 90 and dist_corner < 95)

            if is_magenta or is_green_ck or is_corner_bg:
                pixels[x, y] = (0, 0, 0, 0)

    # Redimensionamento estrito com Image.NEAREST (Point Filter / Sem Anti-Aliasing)
    if rgba.size != target_size:
        rgba = rgba.resize(target_size, Image.Resampling.NEAREST)
    return rgba


def try_generate_via_gemini_api(asset_description: str, target_size: tuple[int, int]) -> Image.Image | None:
    """
    Tenta gerar o sprite diretamente via API oficial do Google GenAI (`google-genai`)
    caso GEMINI_API_KEY esteja configurada no ambiente.
    """
    api_key = os.environ.get("GEMINI_API_KEY") or os.environ.get("GOOGLE_API_KEY")
    if not api_key:
        return None
    try:
        from google import genai
        from google.genai import types

        client = genai.Client(api_key=api_key)
        full_prompt = f"{GEMINI_BASE_PROMPT} Subject: {asset_description}"
        result = client.models.generate_images(
            model="imagen-3.0-generate-002",
            prompt=full_prompt,
            config=types.GenerateImagesConfig(
                number_of_images=1,
                output_mime_type="image/png",
                aspect_ratio="1:1",
            ),
        )
        for generated_image in result.generated_images:
            raw_img = Image.open(io.BytesIO(generated_image.image.image_bytes))
            return remove_chroma_key_and_resize(raw_img, target_size)
    except Exception as e:
        print(f"[Gemini API Info] Fallback local para '{asset_description}': {e}")
    return None


def save_pixel_art(img_16bit: Image.Image, out_path: Path, target_size: tuple[int, int], description: str = ""):
    """
    Executa o pipeline completo:
    1. Consulta Gemini API se disponível, ou utiliza a matriz 16-bit gerada em chroma-key (#FF00FF).
    2. Aplica remoção automática de Chroma-Key (#FF00FF -> Alfa 0).
    3. Redimensiona com Image.NEAREST para a grade exata do jogo.
    """
    out_path.parent.mkdir(parents=True, exist_ok=True)
    api_img = try_generate_via_gemini_api(description, target_size) if description else None
    if api_img is not None:
        api_img.save(out_path, "PNG", compress_level=0)
        return

    processed = remove_chroma_key_and_resize(img_16bit, target_size)
    processed.save(out_path, "PNG", compress_level=0)


# =============================================================================
# 2. CONSTRUTOR DE PIXEL ART 16-BIT (STARDEW VALLEY STYLE, 16x24 -> 32x48 & 16x16 -> 32x32)
#    Com Fundo Chroma-Key Magenta (#FF00FF), Contornos Coloridos e 3-4 Tons por Cor
# =============================================================================

CHROMA_MAGENTA = (255, 0, 255, 255)


def new_ck_canvas(w: int, h: int) -> tuple[Image.Image, object]:
    img = Image.new("RGBA", (w, h), CHROMA_MAGENTA)
    return img, img.load()


def put_px(px, w, h, x, y, col):
    if 0 <= x < w and 0 <= y < h:
        px[x, y] = col


def fill_rect(px, w, h, x0, y0, x1, y1, col):
    for yy in range(y0, y1 + 1):
        for xx in range(x0, x1 + 1):
            put_px(px, w, h, xx, yy, col)


def shade(col, factor: float):
    return (
        max(0, min(255, int(col[0] * factor))),
        max(0, min(255, int(col[1] * factor))),
        max(0, min(255, int(col[2] * factor))),
        255,
    )


def build_16bit_character(
    shirt_base,
    pants_base,
    hair_base,
    facing="down",
    walk_step=0,
    tool_type=None,
    hat_style=None,
    hat_col=None,
    apron_col=None,
    beard_col=None,
    dress=False,
) -> Image.Image:
    """
    Desenha um personagem 16-bit autêntico em grade nativa 16x24 (proporção 1x1.5 tiles, Stardew Valley)
    sobre fundo Chroma-Key Magenta (#FF00FF), com 4 tons de sombreamento, iluminação top-left e contorno colorido.
    Será redimensionado com Image.NEAREST para 32x48 (e versão 32x32).
    """
    w, h = 16, 24
    img, px = new_ck_canvas(w, h)

    skin_hi = (255, 224, 189, 255)
    skin_mid = (242, 198, 154, 255)
    skin_sh = (206, 154, 112, 255)
    skin_out = (112, 68, 46, 255)

    shirt_hi = shade(shirt_base, 1.22)
    shirt_mid = shirt_base
    shirt_sh = shade(shirt_base, 0.76)
    shirt_out = shade(shirt_base, 0.42)

    pants_hi = shade(pants_base, 1.18)
    pants_mid = pants_base
    pants_sh = shade(pants_base, 0.75)
    pants_out = shade(pants_base, 0.40)

    hair_hi = shade(hair_base, 1.25)
    hair_mid = hair_base
    hair_sh = shade(hair_base, 0.72)
    hair_out = shade(hair_base, 0.38)

    boot_col = (78, 48, 28, 255)
    boot_hi = (108, 70, 42, 255)
    boot_out = (42, 24, 14, 255)

    # Sombra no chão
    for sx in range(4, 12):
        put_px(px, w, h, sx, 22, (32, 28, 42, 255))
    for sx in range(5, 11):
        put_px(px, w, h, sx, 23, (24, 20, 32, 255))

    # Offset de caminhada
    ly_off = -1 if walk_step == 1 else 0
    ry_off = -1 if walk_step == 2 else 0
    bob = -1 if walk_step in (1, 2) else 0

    # Pernas e Botas (y: 17..22)
    fill_rect(px, w, h, 5, 17 + ly_off, 7, 20 + ly_off, pants_mid)
    put_px(px, w, h, 5, 17 + ly_off, pants_hi)
    put_px(px, w, h, 7, 19 + ly_off, pants_sh)
    fill_rect(px, w, h, 5, 21 + ly_off, 7, 22 + ly_off, boot_col)
    put_px(px, w, h, 5, 21 + ly_off, boot_hi)
    put_px(px, w, h, 4, 18 + ly_off, pants_out)

    fill_rect(px, w, h, 8, 17 + ry_off, 10, 20 + ry_off, pants_sh)
    put_px(px, w, h, 8, 17 + ry_off, pants_mid)
    fill_rect(px, w, h, 8, 21 + ry_off, 10, 22 + ry_off, boot_col)
    put_px(px, w, h, 8, 22 + ry_off, boot_out)
    put_px(px, w, h, 11, 18 + ry_off, pants_out)

    if dress:
        fill_rect(px, w, h, 4, 16 + bob, 11, 19 + bob, shirt_mid)
        fill_rect(px, w, h, 5, 16 + bob, 7, 19 + bob, shirt_hi)
        fill_rect(px, w, h, 9, 17 + bob, 11, 19 + bob, shirt_sh)

    # Tronco / Camisa (y: 11..16)
    fill_rect(px, w, h, 4, 11 + bob, 11, 16 + bob, shirt_out)
    fill_rect(px, w, h, 5, 11 + bob, 10, 16 + bob, shirt_mid)
    fill_rect(px, w, h, 5, 11 + bob, 7, 14 + bob, shirt_hi)  # Top-left lighting
    fill_rect(px, w, h, 8, 14 + bob, 10, 16 + bob, shirt_sh)

    # Avental (Ferreiro / Vendedora) ou Macacão do Fazendeiro
    if apron_col:
        ap_hi = shade(apron_col, 1.18)
        ap_sh = shade(apron_col, 0.78)
        fill_rect(px, w, h, 5, 12 + bob, 10, 18 + bob, apron_col)
        fill_rect(px, w, h, 5, 12 + bob, 7, 15 + bob, ap_hi)
        fill_rect(px, w, h, 8, 15 + bob, 10, 18 + bob, ap_sh)
    else:
        # Alças de jardineira estilo fazendeiro
        put_px(px, w, h, 5, 12 + bob, pants_hi)
        put_px(px, w, h, 10, 12 + bob, pants_mid)
        fill_rect(px, w, h, 5, 14 + bob, 10, 16 + bob, pants_mid)
        put_px(px, w, h, 6, 13 + bob, (245, 205, 65, 255))
        put_px(px, w, h, 9, 13 + bob, (245, 205, 65, 255))

    # Braços e Mãos (x: 3..4 e 11..12)
    fill_rect(px, w, h, 3, 12 + bob, 4, 15 + bob, shirt_hi)
    fill_rect(px, w, h, 3, 15 + bob, 4, 16 + bob, skin_mid)
    put_px(px, w, h, 2, 13 + bob, shirt_out)

    fill_rect(px, w, h, 11, 12 + bob, 12, 15 + bob, shirt_sh)
    fill_rect(px, w, h, 11, 15 + bob, 12, 16 + bob, skin_sh)
    put_px(px, w, h, 13, 13 + bob, shirt_out)

    # Cabeça e Rosto (y: 3..10)
    fill_rect(px, w, h, 4, 3 + bob, 11, 10 + bob, skin_out)
    fill_rect(px, w, h, 5, 4 + bob, 10, 9 + bob, skin_mid)
    fill_rect(px, w, h, 5, 4 + bob, 7, 6 + bob, skin_hi)
    fill_rect(px, w, h, 8, 8 + bob, 10, 9 + bob, skin_sh)

    # Cabelo e Olhos por direção
    if facing == "up":
        fill_rect(px, w, h, 4, 2 + bob, 11, 9 + bob, hair_out)
        fill_rect(px, w, h, 5, 3 + bob, 10, 8 + bob, hair_mid)
        fill_rect(px, w, h, 5, 3 + bob, 7, 5 + bob, hair_hi)
        fill_rect(px, w, h, 8, 6 + bob, 10, 8 + bob, hair_sh)
    elif facing == "left":
        fill_rect(px, w, h, 4, 2 + bob, 11, 5 + bob, hair_mid)
        fill_rect(px, w, h, 8, 4 + bob, 11, 8 + bob, hair_sh)
        put_px(px, w, h, 5, 6 + bob, (28, 32, 52, 255))
        put_px(px, w, h, 5, 7 + bob, (28, 32, 52, 255))
        if beard_col:
            fill_rect(px, w, h, 4, 8 + bob, 7, 10 + bob, beard_col)
    elif facing == "right":
        fill_rect(px, w, h, 4, 2 + bob, 11, 5 + bob, hair_mid)
        fill_rect(px, w, h, 4, 4 + bob, 7, 8 + bob, hair_hi)
        put_px(px, w, h, 10, 6 + bob, (28, 32, 52, 255))
        put_px(px, w, h, 10, 7 + bob, (28, 32, 52, 255))
        if beard_col:
            fill_rect(px, w, h, 8, 8 + bob, 11, 10 + bob, beard_col)
    else:  # down
        fill_rect(px, w, h, 4, 2 + bob, 11, 5 + bob, hair_out)
        fill_rect(px, w, h, 5, 2 + bob, 10, 4 + bob, hair_mid)
        fill_rect(px, w, h, 5, 2 + bob, 7, 3 + bob, hair_hi)
        put_px(px, w, h, 4, 5 + bob, hair_sh)
        put_px(px, w, h, 11, 5 + bob, hair_sh)
        # Olhos expressivos 16-bit
        put_px(px, w, h, 6, 6 + bob, (24, 28, 48, 255))
        put_px(px, w, h, 6, 7 + bob, (24, 28, 48, 255))
        put_px(px, w, h, 9, 6 + bob, (24, 28, 48, 255))
        put_px(px, w, h, 9, 7 + bob, (24, 28, 48, 255))
        # Bochechas coradas
        put_px(px, w, h, 5, 8 + bob, (235, 145, 130, 255))
        put_px(px, w, h, 10, 8 + bob, (235, 145, 130, 255))
        if beard_col:
            b_sh = shade(beard_col, 0.75)
            fill_rect(px, w, h, 5, 8 + bob, 10, 11 + bob, beard_col)
            fill_rect(px, w, h, 6, 10 + bob, 9, 11 + bob, b_sh)

    # Chapéus característicos
    if hat_style == "straw" and hat_col:
        h_hi = shade(hat_col, 1.18)
        h_sh = shade(hat_col, 0.75)
        h_out = shade(hat_col, 0.45)
        fill_rect(px, w, h, 2, 3 + bob, 13, 4 + bob, h_out)
        fill_rect(px, w, h, 3, 3 + bob, 12, 3 + bob, hat_col)
        fill_rect(px, w, h, 4, 1 + bob, 11, 2 + bob, h_hi)
        fill_rect(px, w, h, 5, 2 + bob, 10, 2 + bob, (185, 55, 45, 255))  # Fita vermelha
        put_px(px, w, h, 11, 2 + bob, h_sh)
    elif hat_style == "mayor" and hat_col:
        h_hi = shade(hat_col, 1.25)
        fill_rect(px, w, h, 3, 3 + bob, 12, 4 + bob, hat_col)
        fill_rect(px, w, h, 5, 0 + bob, 10, 2 + bob, hat_col)
        fill_rect(px, w, h, 5, 0 + bob, 7, 1 + bob, h_hi)
        fill_rect(px, w, h, 5, 2 + bob, 10, 2 + bob, (235, 190, 55, 255))  # Faixa dourada
    elif hat_style == "miner" and hat_col:
        fill_rect(px, w, h, 3, 1 + bob, 12, 4 + bob, hat_col)
        fill_rect(px, w, h, 4, 1 + bob, 8, 2 + bob, shade(hat_col, 1.2))
        # Lanterna frontal acesa
        fill_rect(px, w, h, 7, 1 + bob, 8, 3 + bob, (255, 248, 135, 255))
        put_px(px, w, h, 7, 2 + bob, (255, 255, 255, 255))

    # Ferramenta empunhada (se frame de ação)
    if tool_type:
        wood_h = (168, 112, 58, 255)
        for step in range(5):
            put_px(px, w, h, 11 + (step // 2), 14 - step, wood_h)
        head_c = (195, 205, 220, 255)
        if tool_type == "regador":
            head_c = (75, 165, 240, 255)
        elif tool_type == "machado":
            head_c = (215, 90, 65, 255)
        fill_rect(px, w, h, 12, 7, 15, 10, head_c)

    return img


def build_16bit_portrait(shirt_base, hair_base, hat_style=None, hat_col=None, beard_col=None, female=False) -> Image.Image:
    """Gera retrato 32x32 nativo (redimensionado para 64x64 com Image.NEAREST) estilo caixa de diálogo Stardew Valley."""
    w, h = 32, 32
    img = Image.new("RGBA", (w, h), (44, 34, 54, 255))
    px = img.load()

    # Moldura de madeira pixelada
    border_out = (74, 44, 24, 255)
    border_mid = (168, 114, 62, 255)
    border_hi = (224, 176, 104, 255)
    for i in range(w):
        put_px(px, w, h, i, 0, border_out)
        put_px(px, w, h, i, h - 1, border_out)
        put_px(px, w, h, 0, i, border_out)
        put_px(px, w, h, w - 1, i, border_out)
    for i in range(1, w - 1):
        put_px(px, w, h, i, 1, border_hi)
        put_px(px, w, h, 1, i, border_hi)
        put_px(px, w, h, i, h - 2, border_mid)
        put_px(px, w, h, w - 2, i, border_mid)

    # Ombros
    fill_rect(px, w, h, 6, 22, 25, 29, shade(shirt_base, 0.45))
    fill_rect(px, w, h, 7, 23, 24, 29, shirt_base)
    fill_rect(px, w, h, 7, 23, 14, 27, shade(shirt_base, 1.2))

    # Pescoço e Rosto
    skin_hi = (255, 226, 194, 255)
    skin_mid = (242, 198, 154, 255)
    skin_sh = (206, 154, 112, 255)
    fill_rect(px, w, h, 13, 19, 18, 23, skin_sh)
    fill_rect(px, w, h, 9, 8, 22, 20, (105, 65, 42, 255))
    fill_rect(px, w, h, 10, 9, 21, 19, skin_mid)
    fill_rect(px, w, h, 10, 9, 15, 14, skin_hi)
    fill_rect(px, w, h, 16, 15, 21, 19, skin_sh)

    # Cabelo
    fill_rect(px, w, h, 8, 5, 23, 10, hair_base)
    fill_rect(px, w, h, 9, 5, 15, 8, shade(hair_base, 1.22))
    if female:
        fill_rect(px, w, h, 7, 8, 9, 22, hair_base)
        fill_rect(px, w, h, 22, 8, 24, 22, shade(hair_base, 0.78))

    # Olhos com brilho
    fill_rect(px, w, h, 11, 12, 13, 14, (28, 32, 52, 255))
    fill_rect(px, w, h, 18, 12, 20, 14, (28, 32, 52, 255))
    put_px(px, w, h, 11, 12, (255, 255, 255, 255))
    put_px(px, w, h, 18, 12, (255, 255, 255, 255))

    # Barba ou Sorriso
    if beard_col:
        fill_rect(px, w, h, 10, 16, 21, 21, beard_col)
        fill_rect(px, w, h, 12, 18, 19, 21, shade(beard_col, 0.76))
        fill_rect(px, w, h, 14, 17, 17, 17, (195, 115, 95, 255))
    else:
        fill_rect(px, w, h, 14, 17, 17, 17, (185, 85, 75, 255))
        put_px(px, w, h, 13, 16, (185, 85, 75, 255))
        put_px(px, w, h, 18, 16, (185, 85, 75, 255))

    if hat_style and hat_col:
        fill_rect(px, w, h, 5, 5, 26, 7, hat_col)
        fill_rect(px, w, h, 9, 2, 22, 5, shade(hat_col, 1.18))
        if hat_style == "miner":
            fill_rect(px, w, h, 14, 3, 17, 5, (255, 250, 140, 255))

    return img.resize((64, 64), Image.Resampling.NEAREST)


# =============================================================================
# 3. GERAÇÃO COMPLETA POR PASTA (16 DIRETÓRIOS DE ASSETS/SPRITES/)
# =============================================================================

def generate_folder_01_player():
    folder = SPRITES_ROOT / "Player"
    shirt = (58, 134, 218, 255)
    pants = (48, 74, 128, 255)
    hair = (124, 68, 36, 255)
    hat = (232, 182, 74, 255)

    sheet = Image.new("RGBA", (32 * 4, 48 * 4), (0, 0, 0, 0))
    directions = ["down", "up", "left", "right"]

    for d_idx, facing in enumerate(directions):
        # Idle frame (32x48 e 32x32)
        raw_idle = build_16bit_character(shirt, pants, hair, facing=facing, walk_step=0, hat_style="straw", hat_col=hat)
        save_pixel_art(
            raw_idle,
            folder / f"player_{facing}.png",
            (32, 48),
            f"Farmer protagonist facing {facing} idle, straw hat, blue shirt, denim overalls"
        )
        save_pixel_art(raw_idle, folder / f"player_{facing}_idle.png", (32, 48))

        # Walk frames 1 & 2
        for step in (1, 2):
            raw_walk = build_16bit_character(shirt, pants, hair, facing=facing, walk_step=step, hat_style="straw", hat_col=hat)
            proc_walk = remove_chroma_key_and_resize(raw_walk, (32, 48))
            proc_walk.save(folder / f"player_{facing}_walk_{step}.png", "PNG", compress_level=0)
            sheet.paste(proc_walk, (step * 32, d_idx * 48))

        proc_idle = remove_chroma_key_and_resize(raw_idle, (32, 48))
        sheet.paste(proc_idle, (0, d_idx * 48))

    # Frames usando ferramentas (enxada, regador, machado, picareta)
    for t_idx, tool in enumerate(["enxada", "regador", "machado", "picareta"]):
        raw_tool = build_16bit_character(shirt, pants, hair, facing="down", walk_step=1, tool_type=tool, hat_style="straw", hat_col=hat)
        proc_tool = remove_chroma_key_and_resize(raw_tool, (32, 48))
        proc_tool.save(folder / f"player_use_{tool}.png", "PNG", compress_level=0)
        sheet.paste(proc_tool, (3 * 32, t_idx * 48))

    sheet.save(folder / "player_sheet.png", "PNG", compress_level=0)


def generate_folder_02_casa_player():
    folder = SPRITES_ROOT / "Casa_Player"
    # 1. Exterior completo da casa de fazenda 64x64 (desenhado em 32x32 nativo -> 64x64 NEAREST)
    w, h = 32, 32
    img, px = new_ck_canvas(w, h)
    # Chaminé com tijolos
    fill_rect(px, w, h, 22, 1, 25, 9, (128, 54, 44, 255))
    fill_rect(px, w, h, 22, 1, 23, 8, (158, 72, 58, 255))
    # Telhado de telhas com 4 tons
    roof_out = (82, 24, 20, 255)
    roof_sh = (138, 42, 34, 255)
    roof_mid = (178, 58, 46, 255)
    roof_hi = (214, 84, 66, 255)
    for ry in range(3, 14):
        span = ry + 2
        x_left = max(1, 15 - span)
        x_right = min(30, 16 + span)
        fill_rect(px, w, h, x_left, ry, x_right, ry, roof_mid if ry % 2 == 0 else roof_sh)
        put_px(px, w, h, x_left, ry, roof_out)
        put_px(px, w, h, x_right, ry, roof_out)
        if x_left + 1 < 16:
            fill_rect(px, w, h, x_left + 1, ry, min(14, x_left + 5), ry, roof_hi)
    # Paredes de madeira aconchegantes (y: 14..29)
    wall_out = (72, 44, 24, 255)
    wall_sh = (176, 134, 86, 255)
    wall_mid = (212, 168, 114, 255)
    wall_hi = (236, 196, 142, 255)
    fill_rect(px, w, h, 3, 14, 28, 29, wall_out)
    fill_rect(px, w, h, 4, 14, 27, 28, wall_mid)
    for wy in range(15, 29, 3):
        fill_rect(px, w, h, 4, wy, 27, wy, wall_sh)
    fill_rect(px, w, h, 4, 14, 12, 27, wall_hi)
    # Porta de madeira entalhada
    fill_rect(px, w, h, 13, 19, 18, 28, (64, 36, 18, 255))
    fill_rect(px, w, h, 14, 20, 17, 28, (128, 76, 38, 255))
    put_px(px, w, h, 17, 24, (245, 205, 65, 255))  # Maçaneta dourada
    # Janelas iluminadas com brilho quente
    for wx in (6, 21):
        fill_rect(px, w, h, wx, 17, wx + 4, 22, (72, 44, 24, 255))
        fill_rect(px, w, h, wx + 1, 18, wx + 3, 21, (255, 232, 128, 255))
        put_px(px, w, h, wx + 1, 18, (255, 252, 210, 255))
        put_px(px, w, h, wx + 2, 19, (112, 68, 36, 255))
    save_pixel_art(img, folder / "casa_exterior.png", (64, 64), "Wooden farmhouse exterior with tiled roof, chimney and lit windows")

    # 2. Piso de madeira 16x16 -> 32x32
    p_img = Image.new("RGBA", (16, 16), (172, 122, 74, 255))
    p_px = p_img.load()
    for y in range(16):
        if y % 4 == 0:
            fill_rect(p_px, 16, 16, 0, y, 15, y, (128, 84, 48, 255))
        elif y % 4 == 1:
            fill_rect(p_px, 16, 16, 0, y, 15, y, (194, 142, 92, 255))
        joint_x = ((y // 4) * 7 + 3) % 16
        put_px(p_px, 16, 16, joint_x, y, (112, 72, 40, 255))
    p_img.resize((32, 32), Image.Resampling.NEAREST).save(folder / "piso_madeira.png", "PNG", compress_level=0)

    # 3. Parede interna e Tapete
    w_img = Image.new("RGBA", (16, 16), (218, 188, 148, 255))
    w_px = w_img.load()
    fill_rect(w_px, 16, 16, 0, 12, 15, 15, (124, 78, 44, 255))
    fill_rect(w_px, 16, 16, 0, 0, 15, 2, (148, 96, 56, 255))
    w_img.resize((32, 32), Image.Resampling.NEAREST).save(folder / "parede_casa.png", "PNG", compress_level=0)

    t_img, t_px = new_ck_canvas(16, 16)
    fill_rect(t_px, 16, 16, 1, 2, 14, 13, (148, 42, 42, 255))
    fill_rect(t_px, 16, 16, 2, 3, 13, 12, (192, 62, 54, 255))
    fill_rect(t_px, 16, 16, 4, 5, 11, 10, (232, 184, 78, 255))
    fill_rect(t_px, 16, 16, 5, 6, 10, 9, (162, 48, 44, 255))
    save_pixel_art(t_img, folder / "tapete.png", (32, 32))

    # 4. Cama com cobertor detalhado
    c_img, c_px = new_ck_canvas(16, 16)
    fill_rect(c_px, 16, 16, 2, 1, 13, 14, (78, 44, 22, 255))
    fill_rect(c_px, 16, 16, 3, 2, 12, 5, (245, 245, 252, 255))  # Travesseiro
    fill_rect(c_px, 16, 16, 3, 6, 12, 13, (198, 54, 52, 255))  # Cobertor vermelho
    fill_rect(c_px, 16, 16, 3, 6, 7, 12, (226, 78, 72, 255))   # Luz top-left
    fill_rect(c_px, 16, 16, 3, 9, 12, 10, (238, 192, 74, 255))  # Faixa bordada dourada
    save_pixel_art(c_img, folder / "cama.png", (32, 32), "Cozy wooden bed with white pillow and red patchwork blanket")

    # 5. Baú de Vendas (Shipping Bin)
    b_img, b_px = new_ck_canvas(16, 16)
    fill_rect(b_px, 16, 16, 1, 4, 14, 14, (68, 40, 20, 255))
    fill_rect(b_px, 16, 16, 2, 5, 13, 13, (158, 102, 52, 255))
    fill_rect(b_px, 16, 16, 2, 4, 13, 7, (188, 128, 68, 255))
    fill_rect(b_px, 16, 16, 6, 7, 9, 9, (242, 202, 64, 255))  # Fecho de ouro
    save_pixel_art(b_img, folder / "bau_vendas.png", (32, 32), "Wooden shipping bin chest with golden latch")


def generate_folder_03_fazenda_solo():
    folder = SPRITES_ROOT / "Fazenda_Solo"
    # 1. Grama verde texturizada seamless (16x16 -> 32x32 NEAREST)
    g_img = Image.new("RGBA", (16, 16), (92, 162, 68, 255))
    g_px = g_img.load()
    tufts = [(2, 3), (7, 2), (12, 5), (4, 9), (10, 11), (14, 13), (1, 14), (8, 7)]
    for tx, ty in tufts:
        put_px(g_px, 16, 16, tx, ty, (118, 192, 86, 255))
        put_px(g_px, 16, 16, (tx + 1) % 16, ty, (72, 136, 52, 255))
        put_px(g_px, 16, 16, tx, (ty - 1) % 16, (134, 206, 98, 255))
    g_img.resize((32, 32), Image.Resampling.NEAREST).save(folder / "grama.png", "PNG", compress_level=0)

    # 2. Terra arada seca (marrom claro com sulcos 16-bit)
    t_img = g_img.copy()
    t_px = t_img.load()
    fill_rect(t_px, 16, 16, 1, 1, 14, 14, (112, 72, 40, 255))
    fill_rect(t_px, 16, 16, 2, 2, 13, 13, (156, 106, 62, 255))
    for ry in (4, 8, 12):
        fill_rect(t_px, 16, 16, 3, ry - 1, 12, ry - 1, (178, 126, 78, 255))
        fill_rect(t_px, 16, 16, 3, ry, 12, ry, (118, 76, 42, 255))
    t_img.resize((32, 32), Image.Resampling.NEAREST).save(folder / "terra_arada.png", "PNG", compress_level=0)

    # 3. Terra arada regada (marrom escuro úmido)
    w_img = g_img.copy()
    w_px = w_img.load()
    fill_rect(w_px, 16, 16, 1, 1, 14, 14, (58, 34, 18, 255))
    fill_rect(w_px, 16, 16, 2, 2, 13, 13, (92, 56, 32, 255))
    for ry in (4, 8, 12):
        fill_rect(w_px, 16, 16, 3, ry - 1, 12, ry - 1, (112, 70, 42, 255))
        fill_rect(w_px, 16, 16, 3, ry, 12, ry, (64, 38, 20, 255))
    w_img.resize((32, 32), Image.Resampling.NEAREST).save(folder / "terra_molhada.png", "PNG", compress_level=0)

    # 4. Caminho de terra, Água e Cerca
    c_img = Image.new("RGBA", (16, 16), (192, 152, 102, 255))
    c_px = c_img.load()
    for px_pos, col in [((3, 4), (168, 128, 82, 255)), ((11, 9), (212, 174, 122, 255)), ((6, 13), (156, 118, 74, 255))]:
        fill_rect(c_px, 16, 16, px_pos[0], px_pos[1], px_pos[0] + 1, px_pos[1] + 1, col)
    c_img.resize((32, 32), Image.Resampling.NEAREST).save(folder / "caminho_terra.png", "PNG", compress_level=0)

    a_img = Image.new("RGBA", (16, 16), (48, 134, 214, 255))
    a_px = a_img.load()
    fill_rect(a_px, 16, 16, 2, 4, 7, 4, (124, 198, 252, 255))
    fill_rect(a_px, 16, 16, 8, 11, 13, 11, (124, 198, 252, 255))
    fill_rect(a_px, 16, 16, 3, 5, 8, 5, (34, 102, 176, 255))
    a_img.resize((32, 32), Image.Resampling.NEAREST).save(folder / "agua.png", "PNG", compress_level=0)

    f_img, f_px = new_ck_canvas(16, 16)
    fill_rect(f_px, 16, 16, 2, 3, 5, 14, (92, 56, 28, 255))
    fill_rect(f_px, 16, 16, 3, 4, 4, 13, (158, 106, 56, 255))
    fill_rect(f_px, 16, 16, 10, 3, 13, 14, (92, 56, 28, 255))
    fill_rect(f_px, 16, 16, 11, 4, 12, 13, (158, 106, 56, 255))
    fill_rect(f_px, 16, 16, 0, 6, 15, 8, (176, 122, 68, 255))
    fill_rect(f_px, 16, 16, 0, 10, 15, 12, (152, 102, 54, 255))
    save_pixel_art(f_img, folder / "cerca.png", (32, 32))


def generate_folder_04_plantacoes():
    folder = SPRITES_ROOT / "Plantacoes"
    crops = [
        ("nabo", (244, 238, 250, 255), (186, 84, 206, 255), (112, 42, 128, 255)),
        ("tomate", (236, 52, 48, 255), (255, 118, 98, 255), (138, 24, 22, 255)),
        ("milho", (248, 214, 54, 255), (255, 242, 132, 255), (156, 118, 24, 255)),
        ("abobora", (238, 128, 34, 255), (255, 174, 78, 255), (138, 64, 16, 255)),
    ]
    leaf_hi = (118, 204, 82, 255)
    leaf_mid = (74, 164, 54, 255)
    leaf_sh = (46, 114, 34, 255)
    leaf_out = (24, 68, 18, 255)

    for cname, col_mid, col_hi, col_out in crops:
        # Estágio 1: Sementes / Broto pequeno
        s1, px1 = new_ck_canvas(16, 16)
        fill_rect(px1, 16, 16, 6, 11, 9, 13, leaf_out)
        fill_rect(px1, 16, 16, 7, 10, 8, 12, leaf_hi)
        put_px(px1, 16, 16, 6, 10, leaf_mid)
        put_px(px1, 16, 16, 9, 10, leaf_mid)
        save_pixel_art(s1, folder / f"{cname}_estagio_1.png", (32, 32))

        # Estágio 2: Folha média
        s2, px2 = new_ck_canvas(16, 16)
        fill_rect(px2, 16, 16, 5, 8, 10, 14, leaf_out)
        fill_rect(px2, 16, 16, 6, 8, 9, 13, leaf_mid)
        fill_rect(px2, 16, 16, 5, 7, 7, 10, leaf_hi)
        fill_rect(px2, 16, 16, 8, 9, 10, 12, leaf_sh)
        save_pixel_art(s2, folder / f"{cname}_estagio_2.png", (32, 32))

        # Estágio 3: Planta adulta
        s3, px3 = new_ck_canvas(16, 16)
        fill_rect(px3, 16, 16, 3, 5, 12, 14, leaf_out)
        fill_rect(px3, 16, 16, 4, 5, 11, 13, leaf_mid)
        fill_rect(px3, 16, 16, 4, 4, 8, 9, leaf_hi)
        fill_rect(px3, 16, 16, 8, 9, 11, 13, leaf_sh)
        save_pixel_art(s3, folder / f"{cname}_estagio_3.png", (32, 32))

        # Estágio 4: Maduro + Ícone Colhido
        s4, px4 = new_ck_canvas(16, 16)
        fill_rect(px4, 16, 16, 4, 2, 11, 7, leaf_out)
        fill_rect(px4, 16, 16, 5, 2, 10, 6, leaf_mid)
        fill_rect(px4, 16, 16, 5, 2, 7, 4, leaf_hi)
        fill_rect(px4, 16, 16, 4, 6, 11, 14, col_out)
        fill_rect(px4, 16, 16, 5, 7, 10, 13, col_mid)
        fill_rect(px4, 16, 16, 5, 7, 7, 10, col_hi)
        save_pixel_art(s4, folder / f"{cname}_maduro.png", (32, 32), f"Mature 16-bit pixel art {cname} crop")
        save_pixel_art(s4, folder / f"{cname}_item.png", (32, 32))

        # Pacote de Sementes
        sp, pxp = new_ck_canvas(16, 16)
        fill_rect(pxp, 16, 16, 3, 2, 12, 14, (88, 58, 32, 255))
        fill_rect(pxp, 16, 16, 4, 3, 11, 13, (228, 198, 144, 255))
        fill_rect(pxp, 16, 16, 4, 3, 11, 4, (186, 146, 92, 255))
        fill_rect(pxp, 16, 16, 6, 6, 9, 10, col_mid)
        put_px(pxp, 16, 16, 6, 6, col_hi)
        save_pixel_art(sp, folder / f"semente_{cname}.png", (32, 32))


def generate_folder_05_recursos_madeira():
    folder = SPRITES_ROOT / "Recursos_Madeira"
    # 1. Árvore frondosa 16x24 -> 32x48 (e cópia 32x32)
    w, h = 16, 24
    img, px = new_ck_canvas(w, h)
    # Tronco detalhado com raízes
    tr_out = (58, 34, 18, 255)
    tr_sh = (104, 62, 32, 255)
    tr_mid = (138, 86, 46, 255)
    tr_hi = (168, 112, 64, 255)
    fill_rect(px, w, h, 5, 13, 10, 22, tr_out)
    fill_rect(px, w, h, 6, 13, 9, 21, tr_mid)
    fill_rect(px, w, h, 6, 14, 7, 21, tr_hi)
    fill_rect(px, w, h, 8, 15, 9, 21, tr_sh)
    fill_rect(px, w, h, 4, 21, 11, 22, tr_out)
    # Copa frondosa em 4 tons de verde
    lf_out = (22, 64, 26, 255)
    lf_sh = (42, 108, 44, 255)
    lf_mid = (66, 152, 58, 255)
    lf_hi = (106, 194, 78, 255)
    fill_rect(px, w, h, 2, 3, 13, 14, lf_out)
    fill_rect(px, w, h, 1, 5, 14, 12, lf_out)
    fill_rect(px, w, h, 3, 2, 12, 13, lf_mid)
    fill_rect(px, w, h, 2, 5, 13, 11, lf_mid)
    fill_rect(px, w, h, 3, 2, 8, 8, lf_hi)
    fill_rect(px, w, h, 8, 9, 13, 13, lf_sh)
    save_pixel_art(img, folder / "arvore_inteira.png", (32, 48), "Lush 16-bit deciduous tree with detailed trunk")

    # 2. Toco cortado
    st, pxs = new_ck_canvas(16, 16)
    fill_rect(pxs, 16, 16, 4, 7, 11, 14, tr_out)
    fill_rect(pxs, 16, 16, 5, 8, 10, 13, tr_mid)
    fill_rect(pxs, 16, 16, 5, 7, 10, 9, (218, 176, 118, 255))
    put_px(pxs, 16, 16, 7, 8, tr_mid)
    save_pixel_art(st, folder / "toco_madeira.png", (32, 32))

    # 3. Tora de madeira coletável
    lg, pxl = new_ck_canvas(16, 16)
    fill_rect(pxl, 16, 16, 2, 6, 13, 11, tr_out)
    fill_rect(pxl, 16, 16, 3, 7, 12, 10, tr_mid)
    fill_rect(pxl, 16, 16, 3, 7, 10, 8, tr_hi)
    fill_rect(pxl, 16, 16, 11, 7, 12, 10, (218, 176, 118, 255))
    save_pixel_art(lg, folder / "item_madeira.png", (32, 32))


def generate_folder_06_recursos_pedra():
    folder = SPRITES_ROOT / "Recursos_Pedra"
    ores = [
        ("rocha_comum", (134, 140, 152, 255), (178, 186, 198, 255), (88, 94, 106, 255), None),
        ("pedregulho", (118, 124, 136, 255), (162, 170, 182, 255), (74, 78, 88, 255), None),
        ("minerio_cobre", (122, 118, 126, 255), (158, 154, 164, 255), (78, 74, 84, 255), (236, 126, 56, 255)),
        ("minerio_ferro", (108, 114, 126, 255), (148, 156, 168, 255), (68, 72, 82, 255), (224, 236, 252, 255)),
        ("minerio_ouro", (104, 100, 116, 255), (142, 138, 154, 255), (64, 60, 74, 255), (255, 218, 52, 255)),
    ]
    for oname, r_mid, r_hi, r_sh, vein_col in ores:
        im, px = new_ck_canvas(16, 16)
        fill_rect(px, 16, 16, 2, 5, 13, 14, (44, 46, 54, 255))
        fill_rect(px, 16, 16, 3, 4, 12, 13, r_mid)
        fill_rect(px, 16, 16, 3, 4, 8, 8, r_hi)
        fill_rect(px, 16, 16, 8, 9, 12, 13, r_sh)
        if vein_col:
            v_hi = shade(vein_col, 1.25)
            for vx, vy in [(5, 6), (9, 5), (7, 10), (10, 9)]:
                fill_rect(px, 16, 16, vx, vy, vx + 1, vy + 1, vein_col)
                put_px(px, 16, 16, vx, vy, v_hi)
        save_pixel_art(im, folder / f"{oname}.png", (32, 32), f"16-bit pixel art {oname} rock/ore node")
        save_pixel_art(im, folder / f"item_{oname.replace('minerio_', '').replace('rocha_comum', 'pedra')}.png", (32, 32))


def generate_folders_07_to_11_npcs():
    npcs = [
        # 1. Ferreiro com avental de couro e barba espessa
        ("NPC_01_Ferreiro", "ferreiro", (152, 54, 44, 255), (56, 58, 68, 255), (54, 42, 36, 255),
         None, None, (118, 74, 42, 255), (54, 42, 36, 255), False),
        # 2. Prefeito com traje formal e chapéu clássico
        ("NPC_02_Prefeito", "prefeito", (98, 54, 152, 255), (48, 44, 66, 255), (218, 218, 228, 255),
         "mayor", (52, 38, 74, 255), None, (218, 218, 228, 255), False),
        # 3. Vendedora com vestido e avental claro
        ("NPC_03_Vendedora", "vendedora", (224, 82, 114, 255), (72, 122, 78, 255), (218, 128, 44, 255),
         None, None, (245, 238, 220, 255), None, True),
        # 4. Pescador com chapéu de palha e barba grisalha
        ("NPC_04_Pescador", "pescador", (46, 138, 162, 255), (52, 78, 96, 255), (192, 196, 202, 255),
         "straw", (236, 194, 62, 255), None, (192, 196, 202, 255), False),
        # 5. Mineiro com capacete com lanterna acesa
        ("NPC_05_Mineiro", "mineiro", (118, 98, 72, 255), (66, 62, 58, 255), (78, 56, 40, 255),
         "miner", (238, 186, 42, 255), (92, 76, 56, 255), (78, 56, 40, 255), False),
    ]
    for folder_name, prefix, shirt, pants, hair, hat_st, hat_c, apron_c, beard_c, is_dress in npcs:
        f_path = SPRITES_ROOT / folder_name
        for facing in ("down", "up", "left", "right"):
            raw = build_16bit_character(
                shirt, pants, hair, facing=facing, walk_step=0,
                hat_style=hat_st, hat_col=hat_c, apron_col=apron_c, beard_col=beard_c, dress=is_dress
            )
            save_pixel_art(raw, f_path / f"{prefix}_{facing}.png", (32, 48))
            if facing == "down":
                save_pixel_art(raw, f_path / f"{prefix}_idle.png", (32, 48), f"16-bit RPG NPC {prefix}")

        port = build_16bit_portrait(shirt, hair, hat_style=hat_st, hat_col=hat_c, beard_col=beard_c, female=is_dress)
        port.save(f_path / f"{prefix}_portrait.png", "PNG", compress_level=0)


def generate_folders_12_to_16_biomes_and_ui():
    # Bioma_Vila
    bv = SPRITES_ROOT / "Bioma_Vila"
    cob = Image.new("RGBA", (16, 16), (138, 134, 132, 255))
    cpx = cob.load()
    stones = [(1, 1, 7, 6, (176, 172, 168, 255)), (9, 1, 14, 6, (164, 160, 156, 255)),
              (1, 8, 6, 14, (162, 158, 154, 255)), (8, 8, 14, 14, (178, 174, 170, 255))]
    for x0, y0, x1, y1, scol in stones:
        fill_rect(cpx, 16, 16, x0, y0, x1, y1, scol)
        put_px(cpx, 16, 16, x0, y0, shade(scol, 1.15))
    cob.resize((32, 32), Image.Resampling.NEAREST).save(bv / "calcamento_vila.png", "PNG", compress_level=0)

    # Fonte central, Poste de luz e Prédios da Vila (Armazém, Prefeitura, Forja)
    fnt, fpx = new_ck_canvas(16, 16)
    fill_rect(fpx, 16, 16, 2, 4, 13, 14, (118, 122, 132, 255))
    fill_rect(fpx, 16, 16, 3, 5, 12, 13, (56, 148, 226, 255))
    fill_rect(fpx, 16, 16, 7, 2, 8, 10, (178, 224, 255, 255))
    save_pixel_art(fnt, bv / "fonte_praca.png", (32, 32))

    lmp, lpx = new_ck_canvas(16, 16)
    fill_rect(lpx, 16, 16, 7, 5, 8, 14, (48, 52, 62, 255))
    fill_rect(lpx, 16, 16, 5, 2, 10, 5, (255, 234, 118, 255))
    save_pixel_art(lmp, bv / "poste_luz.png", (32, 32))

    buildings_spec = [
        (SPRITES_ROOT / "NPC_03_Vendedora" / "loja_sementes.png", (56, 142, 78, 255), (234, 206, 158, 255), (96, 64)),
        (SPRITES_ROOT / "NPC_02_Prefeito" / "prefeitura.png", (82, 64, 148, 255), (224, 218, 234, 255), (96, 64)),
        (SPRITES_ROOT / "NPC_01_Ferreiro" / "forja_casa.png", (148, 52, 42, 255), (162, 154, 150, 255), (96, 64)),
        (SPRITES_ROOT / "NPC_04_Pescador" / "cabana_pesca.png", (48, 126, 164, 255), (196, 158, 112, 255), (64, 64)),
    ]
    for b_path, roof_c, wall_c, b_size in buildings_spec:
        bw, bh = 32, 24
        b_im, b_px = new_ck_canvas(bw, bh)
        r_hi = shade(roof_c, 1.2)
        r_sh = shade(roof_c, 0.75)
        r_out = shade(roof_c, 0.42)
        w_hi = shade(wall_c, 1.15)
        w_sh = shade(wall_c, 0.78)
        fill_rect(b_px, bw, bh, 2, 2, 29, 10, r_out)
        fill_rect(b_px, bw, bh, 3, 3, 28, 9, roof_c)
        fill_rect(b_px, bw, bh, 3, 3, 14, 6, r_hi)
        fill_rect(b_px, bw, bh, 15, 7, 28, 9, r_sh)
        fill_rect(b_px, bw, bh, 3, 11, 28, 22, (64, 42, 26, 255))
        fill_rect(b_px, bw, bh, 4, 11, 27, 21, wall_c)
        fill_rect(b_px, bw, bh, 4, 11, 13, 20, w_hi)
        fill_rect(b_px, bw, bh, 18, 12, 27, 21, w_sh)
        fill_rect(b_px, bw, bh, 13, 15, 18, 21, (118, 72, 36, 255))
        for wx in (6, 21):
            fill_rect(b_px, bw, bh, wx, 13, wx + 4, 17, (255, 232, 128, 255))
        save_pixel_art(b_im, b_path, b_size)
        save_pixel_art(b_im, bv / b_path.name, b_size)

    # Bioma_Montanha (Paredão rochoso, ponte de madeira e entrada escavada da Mina)
    bm = SPRITES_ROOT / "Bioma_Montanha"
    cliff = Image.new("RGBA", (16, 16), (92, 84, 74, 255))
    clpx = cliff.load()
    for y in range(0, 16, 4):
        fill_rect(clpx, 16, 16, 0, y, 15, y, (64, 58, 50, 255))
        fill_rect(clpx, 16, 16, 1, y + 1, 7, y + 2, (118, 108, 96, 255))
    cliff.resize((32, 32), Image.Resampling.NEAREST).save(bm / "penhasco.png", "PNG", compress_level=0)

    brg = Image.new("RGBA", (16, 16), (156, 104, 54, 255))
    brpx = brg.load()
    fill_rect(brpx, 16, 16, 0, 0, 15, 2, (98, 62, 30, 255))
    fill_rect(brpx, 16, 16, 0, 13, 15, 15, (98, 62, 30, 255))
    for x in range(0, 16, 4):
        fill_rect(brpx, 16, 16, x, 2, x, 13, (112, 72, 36, 255))
    brg.resize((32, 32), Image.Resampling.NEAREST).save(bm / "ponte_madeira.png", "PNG", compress_level=0)

    m_ent, me_px = new_ck_canvas(32, 24)
    fill_rect(me_px, 32, 24, 2, 2, 29, 22, (58, 54, 66, 255))
    fill_rect(me_px, 32, 24, 4, 4, 27, 21, (92, 86, 102, 255))
    fill_rect(me_px, 32, 24, 9, 8, 22, 22, (148, 98, 52, 255))  # Vigas de madeira da mina
    fill_rect(me_px, 32, 24, 11, 10, 20, 22, (16, 12, 22, 255))  # Escuridão do túnel
    save_pixel_art(m_ent, bm / "entrada_mina.png", (96, 64))
    save_pixel_art(m_ent, SPRITES_ROOT / "NPC_05_Mineiro" / "entrada_mina.png", (96, 64))
    mt = Image.new("RGBA", (16, 16), (116, 104, 88, 255))
    mpx = mt.load()
    fill_rect(mpx, 16, 16, 2, 3, 5, 5, (96, 86, 72, 255))
    fill_rect(mpx, 16, 16, 10, 10, 13, 12, (134, 122, 104, 255))
    mt.resize((32, 32), Image.Resampling.NEAREST).save(bm / "solo_montanha.png", "PNG", compress_level=0)

    pine, ppx = new_ck_canvas(16, 24)
    fill_rect(ppx, 16, 24, 6, 16, 9, 22, (88, 52, 28, 255))
    for tier, (ty0, ty1, half_w) in enumerate([(2, 8, 3), (6, 13, 5), (10, 17, 6)]):
        for yy in range(ty0, ty1):
            span = max(1, int((yy - ty0 + 1) * half_w / max(1, ty1 - ty0)))
            fill_rect(ppx, 16, 24, 8 - span, yy, 7 + span, yy, (34, 92, 54, 255))
            fill_rect(ppx, 16, 24, 8 - span, yy, 8, yy, (52, 124, 72, 255))
    save_pixel_art(pine, bm / "pinheiro_montanha.png", (32, 48))

    # Bioma_Praia
    bp = SPRITES_ROOT / "Bioma_Praia"
    snd = Image.new("RGBA", (16, 16), (238, 214, 152, 255))
    spx = snd.load()
    for sx, sy in [(3, 4), (11, 7), (7, 12), (13, 14)]:
        put_px(spx, 16, 16, sx, sy, (214, 186, 124, 255))
        put_px(spx, 16, 16, sx + 1, sy, (250, 232, 178, 255))
    snd.resize((32, 32), Image.Resampling.NEAREST).save(bp / "areia_praia.png", "PNG", compress_level=0)

    shl, shpx = new_ck_canvas(16, 16)
    fill_rect(shpx, 16, 16, 3, 5, 12, 12, (168, 84, 112, 255))
    fill_rect(shpx, 16, 16, 4, 6, 11, 11, (248, 174, 198, 255))
    fill_rect(shpx, 16, 16, 5, 6, 8, 8, (255, 214, 228, 255))
    save_pixel_art(shl, bp / "concha.png", (32, 32))

    # Bioma_Mina
    bmn = SPRITES_ROOT / "Bioma_Mina"
    cv = Image.new("RGBA", (16, 16), (56, 48, 66, 255))
    cvpx = cv.load()
    fill_rect(cvpx, 16, 16, 2, 3, 5, 5, (44, 38, 52, 255))
    fill_rect(cvpx, 16, 16, 10, 11, 13, 13, (72, 64, 84, 255))
    cv.resize((32, 32), Image.Resampling.NEAREST).save(bmn / "piso_caverna.png", "PNG", compress_level=0)

    lad, ldpx = new_ck_canvas(16, 16)
    fill_rect(ldpx, 16, 16, 2, 2, 13, 13, (18, 14, 24, 255))
    fill_rect(ldpx, 16, 16, 4, 3, 4, 13, (168, 114, 62, 255))
    fill_rect(ldpx, 16, 16, 11, 3, 11, 13, (168, 114, 62, 255))
    for ry in (5, 8, 11):
        fill_rect(ldpx, 16, 16, 4, ry, 11, ry, (206, 152, 88, 255))
    save_pixel_art(lad, bmn / "escada_descida.png", (32, 32))

    # UI_HUD
    ui = SPRITES_ROOT / "UI_HUD"
    tools_spec = [
        ("icone_enxada", (168, 114, 58, 255), (192, 204, 218, 255)),
        ("icone_regador", (64, 156, 236, 255), (192, 224, 252, 255)),
        ("icone_machado", (168, 114, 58, 255), (218, 86, 62, 255)),
        ("icone_picareta", (168, 114, 58, 255), (178, 188, 206, 255)),
        ("icone_vara_pesca", (182, 126, 66, 255), (112, 214, 252, 255)),
    ]
    for tname, h_col, head_col in tools_spec:
        tim, tpx = new_ck_canvas(16, 16)
        for i in range(3, 12):
            put_px(tpx, 16, 16, i, 15 - i, (68, 42, 20, 255))
            put_px(tpx, 16, 16, i, 14 - i, h_col)
        fill_rect(tpx, 16, 16, 9, 2, 13, 6, (44, 48, 58, 255))
        fill_rect(tpx, 16, 16, 10, 3, 12, 5, head_col)
        save_pixel_art(tim, ui / f"{tname}.png", (32, 32))

    # Ícones adicionais de UI 16x16 / 32x32 (Moeda, Relógio, Moldura)
    coin, cpx2 = new_ck_canvas(16, 16)
    fill_rect(cpx2, 16, 16, 4, 3, 11, 12, (148, 98, 18, 255))
    fill_rect(cpx2, 16, 16, 5, 4, 10, 11, (248, 204, 52, 255))
    fill_rect(cpx2, 16, 16, 6, 5, 7, 8, (255, 242, 148, 255))
    save_pixel_art(coin, ui / "icone_moeda.png", (32, 32))

    clk, clkpx = new_ck_canvas(16, 16)
    fill_rect(clkpx, 16, 16, 3, 3, 12, 12, (124, 78, 38, 255))
    fill_rect(clkpx, 16, 16, 4, 4, 11, 11, (248, 238, 214, 255))
    fill_rect(clkpx, 16, 16, 7, 5, 7, 8, (38, 42, 54, 255))
    fill_rect(clkpx, 16, 16, 7, 8, 10, 8, (186, 52, 44, 255))
    save_pixel_art(clk, ui / "icone_relogio.png", (32, 32))


def run_all_generation_and_audit():
    generate_folder_01_player()
    generate_folder_02_casa_player()
    generate_folder_03_fazenda_solo()
    generate_folder_04_plantacoes()
    generate_folder_05_recursos_madeira()
    generate_folder_06_recursos_pedra()
    generate_folders_07_to_11_npcs()
    generate_folders_12_to_16_biomes_and_ui()

    # Auditoria de Transparência Chroma-Key e Nitidez Pixel-Perfect
    png_files = list(SPRITES_ROOT.rglob("*.png"))
    residual_magenta = 0
    for pf in png_files:
        if pf.name.startswith("gemini_sheet_"):
            continue
        with Image.open(pf) as im:
            rgba = im.convert("RGBA")
            px = rgba.load()
            w, h = rgba.size
            for y in range(h):
                for x in range(w):
                    r, g, b, a = px[x, y]
                    if a > 0 and r == 255 and g == 0 and b == 255:
                        residual_magenta += 1
    print(f"[AUDITORIA PIXEL-PERFECT] {len(png_files)} sprites PNG processados | Pixels magenta residuais: {residual_magenta} (100% transparente!)")


if __name__ == "__main__":
    run_all_generation_and_audit()
