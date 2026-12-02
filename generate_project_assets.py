# -*- coding: utf-8 -*-
"""
Gerador de Assets Reais (Sprites Pixel-Art PNG, Áudio WAV, Mapas JSON, Dados e Cenas)
Projeto: Vila Yacanto (2D Top-Down Farming & Life Simulation em C#)
"""

import os
import json
import math
import wave
import struct
from pathlib import Path
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent
SPRITES = ROOT / "Assets" / "Sprites"
MAPS = ROOT / "Assets" / "Maps"
AUDIO = ROOT / "Assets" / "Audio"
FONTS = ROOT / "Assets" / "Fonts"
DATA = ROOT / "Assets" / "Data"
SCENES = ROOT / "Scenes"


def make_character_sprite(path: Path, shirt_col, hair_col, pants_col, hat_col=None, beard_col=None, facing="down"):
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # Shadow
    d.ellipse([7, 26, 25, 31], fill=(0, 0, 0, 95))
    # Legs / Boots
    d.rectangle([10, 21, 14, 28], fill=pants_col)
    d.rectangle([17, 21, 21, 28], fill=pants_col)
    d.rectangle([10, 27, 14, 29], fill=(60, 40, 25, 255))
    d.rectangle([17, 27, 21, 29], fill=(60, 40, 25, 255))
    # Torso / Shirt
    d.rectangle([8, 13, 23, 22], fill=shirt_col, outline=(25, 25, 30, 255))
    # Arms
    d.rectangle([5, 14, 8, 21], fill=shirt_col)
    d.rectangle([23, 14, 26, 21], fill=shirt_col)
    d.rectangle([5, 20, 8, 22], fill=(245, 200, 160, 255))
    d.rectangle([23, 20, 26, 22], fill=(245, 200, 160, 255))
    # Head
    d.rectangle([9, 4, 22, 14], fill=(245, 200, 160, 255), outline=(40, 30, 25, 255))
    # Hair
    if facing == "up":
        d.rectangle([9, 3, 22, 13], fill=hair_col)
    else:
        d.rectangle([9, 3, 22, 7], fill=hair_col)
        if facing in ("down", "left"):
            d.rectangle([11, 8, 13, 10], fill=(30, 30, 45, 255))
        if facing in ("down", "right"):
            d.rectangle([18, 8, 20, 10], fill=(30, 30, 45, 255))
        if beard_col:
            d.rectangle([10, 11, 21, 14], fill=beard_col)
    # Hat
    if hat_col:
        d.rectangle([6, 3, 25, 5], fill=hat_col)
        d.rectangle([9, 1, 22, 4], fill=hat_col)
    img.save(path, "PNG")


def make_portrait(path: Path, shirt_col, hair_col, hat_col=None, beard_col=None):
    img = Image.new("RGBA", (64, 64), (35, 28, 45, 255))
    d = ImageDraw.Draw(img)
    d.rectangle([0, 0, 63, 63], outline=(210, 165, 85, 255), width=2)
    # Shoulders
    d.rectangle([12, 44, 52, 61], fill=shirt_col, outline=(20, 20, 25, 255))
    # Face
    d.rectangle([18, 16, 46, 45], fill=(245, 200, 160, 255), outline=(40, 30, 25, 255))
    # Hair
    d.rectangle([17, 10, 47, 22], fill=hair_col)
    # Eyes
    d.rectangle([23, 26, 27, 31], fill=(25, 30, 40, 255))
    d.rectangle([37, 26, 41, 31], fill=(25, 30, 40, 255))
    d.point((24, 27), fill=(255, 255, 255, 255))
    d.point((38, 27), fill=(255, 255, 255, 255))
    # Smile / Beard
    if beard_col:
        d.rectangle([20, 35, 44, 46], fill=beard_col)
    else:
        d.arc([27, 33, 37, 40], 0, 180, fill=(140, 75, 65, 255), width=2)
    if hat_col:
        d.rectangle([10, 10, 54, 15], fill=hat_col)
        d.rectangle([18, 4, 46, 11], fill=hat_col)
    img.save(path, "PNG")


def generate_all_sprites():
    # 1. Player
    p_dir = SPRITES / "Player"
    for facing in ("down", "up", "left", "right"):
        make_character_sprite(
            p_dir / f"player_{facing}.png",
            shirt_col=(55, 125, 210, 255),
            hair_col=(115, 65, 35, 255),
            pants_col=(45, 65, 115, 255),
            hat_col=(215, 165, 70, 255),
            facing=facing
        )

    # 2. NPCs (5 unique villagers)
    npcs_spec = [
        ("NPC_01_Ferreiro", "ferreiro", (140, 55, 45, 255), (50, 45, 45, 255), (60, 60, 70, 255), None, (55, 45, 40, 255)),
        ("NPC_02_Prefeito", "prefeito", (95, 50, 145, 255), (210, 210, 220, 255), (50, 45, 65, 255), (45, 35, 60, 255), (210, 210, 220, 255)),
        ("NPC_03_Vendedora", "vendedora", (220, 85, 115, 255), (215, 130, 45, 255), (70, 110, 75, 255), None, None),
        ("NPC_04_Pescador", "pescador", (45, 135, 155, 255), (185, 185, 190, 255), (55, 80, 95, 255), (230, 190, 50, 255), (185, 185, 190, 255)),
        ("NPC_05_Mineiro", "mineiro", (110, 95, 70, 255), (75, 55, 40, 255), (65, 60, 55, 255), (235, 185, 40, 255), (75, 55, 40, 255)),
    ]
    for folder, prefix, shirt, hair, pants, hat, beard in npcs_spec:
        nd = SPRITES / folder
        make_character_sprite(nd / f"{prefix}_idle.png", shirt, hair, pants, hat, beard, "down")
        make_portrait(nd / f"{prefix}_portrait.png", shirt, hair, hat, beard)

    # 3. Fazenda_Solo
    fs = SPRITES / "Fazenda_Solo"
    # Grama
    img = Image.new("RGBA", (32, 32), (86, 152, 64, 255))
    d = ImageDraw.Draw(img)
    for pos in [(4, 6), (18, 12), (10, 24), (25, 22), (22, 4)]:
        d.line([pos[0], pos[1], pos[0], pos[1] - 3], fill=(108, 178, 82, 255))
        d.line([pos[0] + 2, pos[1], pos[0] + 3, pos[1] - 2], fill=(68, 132, 50, 255))
    img.save(fs / "grama.png", "PNG")

    # Terra Arada
    img = Image.new("RGBA", (32, 32), (86, 152, 64, 255))
    d = ImageDraw.Draw(img)
    d.rectangle([2, 2, 29, 29], fill=(142, 94, 54, 255), outline=(105, 68, 38, 255))
    for y in (7, 14, 21):
        d.line([5, y, 26, y], fill=(118, 76, 42, 255), width=2)
    img.save(fs / "terra_arada.png", "PNG")

    # Terra Molhada
    img = Image.new("RGBA", (32, 32), (86, 152, 64, 255))
    d = ImageDraw.Draw(img)
    d.rectangle([2, 2, 29, 29], fill=(88, 54, 30, 255), outline=(64, 38, 20, 255))
    for y in (7, 14, 21):
        d.line([5, y, 26, y], fill=(68, 40, 22, 255), width=2)
    img.save(fs / "terra_molhada.png", "PNG")

    # Caminho Terra
    img = Image.new("RGBA", (32, 32), (186, 148, 98, 255))
    d = ImageDraw.Draw(img)
    for pos in [(6, 8), (20, 18), (14, 26), (26, 7)]:
        d.rectangle([pos[0], pos[1], pos[0] + 2, pos[1] + 2], fill=(162, 124, 78, 255))
    img.save(fs / "caminho_terra.png", "PNG")

    # Agua
    img = Image.new("RGBA", (32, 32), (48, 128, 208, 255))
    d = ImageDraw.Draw(img)
    d.line([4, 10, 14, 10], fill=(115, 185, 245, 255), width=2)
    d.line([16, 22, 27, 22], fill=(115, 185, 245, 255), width=2)
    img.save(fs / "agua.png", "PNG")

    # Cerca
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rectangle([4, 6, 10, 29], fill=(145, 98, 52, 255), outline=(85, 54, 28, 255))
    d.rectangle([21, 6, 27, 29], fill=(145, 98, 52, 255), outline=(85, 54, 28, 255))
    d.rectangle([1, 11, 30, 15], fill=(165, 114, 64, 255), outline=(85, 54, 28, 255))
    d.rectangle([1, 20, 30, 24], fill=(165, 114, 64, 255), outline=(85, 54, 28, 255))
    img.save(fs / "cerca.png", "PNG")

    # 4. Plantacoes (Nabo, Tomate, Milho, Abobora)
    pl = SPRITES / "Plantacoes"
    crops = [
        ("nabo", (235, 230, 245, 255), (175, 85, 195, 255)),
        ("tomate", (230, 45, 45, 255), (65, 155, 55, 255)),
        ("milho", (245, 210, 50, 255), (85, 165, 65, 255)),
        ("abobora", (235, 125, 30, 255), (75, 145, 55, 255)),
    ]
    for cname, fruit_col, top_col in crops:
        # Stage 1: Seeds/sprout
        img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        d = ImageDraw.Draw(img)
        d.ellipse([13, 21, 18, 26], fill=(95, 185, 70, 255))
        img.save(pl / f"{cname}_estagio_1.png", "PNG")

        # Stage 2: Young leaves
        img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        d = ImageDraw.Draw(img)
        d.polygon([(16, 26), (9, 16), (16, 19)], fill=(75, 168, 58, 255))
        d.polygon([(16, 26), (23, 16), (16, 19)], fill=(95, 188, 72, 255))
        img.save(pl / f"{cname}_estagio_2.png", "PNG")

        # Stage 3: Bushy plant
        img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        d = ImageDraw.Draw(img)
        d.ellipse([7, 10, 25, 27], fill=(58, 148, 48, 255), outline=(35, 95, 28, 255))
        img.save(pl / f"{cname}_estagio_3.png", "PNG")

        # Stage 4: Mature harvestable crop
        img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        d = ImageDraw.Draw(img)
        d.ellipse([6, 7, 26, 23], fill=(58, 158, 48, 255))
        d.ellipse([9, 13, 23, 28], fill=fruit_col, outline=(40, 30, 20, 255))
        d.ellipse([11, 11, 21, 17], fill=top_col)
        img.save(pl / f"{cname}_maduro.png", "PNG")
        img.save(pl / f"{cname}_item.png", "PNG")

        # Seed packet
        s_img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        sd = ImageDraw.Draw(s_img)
        sd.rectangle([7, 5, 24, 27], fill=(225, 195, 140, 255), outline=(110, 80, 45, 255))
        sd.ellipse([11, 11, 20, 20], fill=fruit_col)
        s_img.save(pl / f"semente_{cname}.png", "PNG")

    # 5. Recursos_Madeira
    rm = SPRITES / "Recursos_Madeira"
    # Arvore
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.ellipse([6, 26, 26, 31], fill=(0, 0, 0, 85))
    d.rectangle([12, 16, 19, 29], fill=(125, 78, 42, 255), outline=(75, 45, 22, 255))
    d.ellipse([3, 2, 28, 21], fill=(48, 132, 54, 255), outline=(28, 85, 32, 255))
    d.ellipse([7, 4, 24, 16], fill=(68, 158, 68, 255))
    img.save(rm / "arvore_inteira.png", "PNG")

    # Toco
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rectangle([10, 19, 21, 28], fill=(125, 78, 42, 255), outline=(75, 45, 22, 255))
    d.ellipse([10, 16, 21, 22], fill=(195, 152, 98, 255), outline=(75, 45, 22, 255))
    img.save(rm / "toco_madeira.png", "PNG")

    # Item Madeira
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rectangle([6, 12, 26, 22], fill=(138, 88, 46, 255), outline=(75, 45, 22, 255))
    d.ellipse([22, 12, 27, 22], fill=(195, 152, 98, 255), outline=(75, 45, 22, 255))
    img.save(rm / "item_madeira.png", "PNG")

    # 6. Recursos_Pedra
    rp = SPRITES / "Recursos_Pedra"
    ores = [
        ("rocha_comum", (130, 135, 145, 255), (165, 170, 180, 255)),
        ("minerio_cobre", (125, 120, 125, 255), (225, 120, 55, 255)),
        ("minerio_ferro", (110, 115, 125, 255), (215, 225, 240, 255)),
        ("minerio_ouro", (105, 100, 115, 255), (250, 210, 45, 255)),
    ]
    for oname, rock_col, vein_col in ores:
        img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        d = ImageDraw.Draw(img)
        d.ellipse([5, 24, 27, 30], fill=(0, 0, 0, 85))
        d.polygon([(5, 25), (8, 10), (17, 7), (25, 12), (27, 25)], fill=rock_col, outline=(55, 58, 65, 255))
        for vx, vy in [(11, 14), (18, 12), (15, 20), (21, 18)]:
            d.rectangle([vx, vy, vx + 3, vy + 3], fill=vein_col)
        img.save(rp / f"{oname}.png", "PNG")

    # 7. Casa_Player & Biomes
    cp = SPRITES / "Casa_Player"
    img = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rectangle([6, 24, 58, 60], fill=(215, 185, 135, 255), outline=(85, 55, 30, 255), width=2)
    d.polygon([(2, 26), (32, 4), (62, 26)], fill=(175, 58, 45, 255), outline=(95, 28, 20, 255))
    d.rectangle([25, 38, 39, 60], fill=(125, 75, 38, 255), outline=(65, 38, 18, 255))
    d.rectangle([11, 32, 20, 42], fill=(135, 205, 245, 255), outline=(65, 38, 18, 255))
    d.rectangle([44, 32, 53, 42], fill=(135, 205, 245, 255), outline=(65, 38, 18, 255))
    img.save(cp / "casa_exterior.png", "PNG")

    # Bau de Vendas (Shipping Bin)
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rectangle([4, 10, 28, 28], fill=(158, 102, 52, 255), outline=(78, 48, 22, 255), width=2)
    d.rectangle([3, 7, 29, 13], fill=(182, 122, 66, 255), outline=(78, 48, 22, 255))
    d.rectangle([13, 12, 19, 16], fill=(235, 195, 55, 255))
    img.save(cp / "bau_vendas.png", "PNG")

    # Cama
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rectangle([5, 3, 27, 29], fill=(125, 78, 42, 255), outline=(65, 38, 18, 255))
    d.rectangle([7, 5, 25, 12], fill=(245, 245, 250, 255))
    d.rectangle([7, 12, 25, 27], fill=(195, 55, 55, 255))
    img.save(cp / "cama.png", "PNG")

    # Piso Madeira
    img = Image.new("RGBA", (32, 32), (168, 118, 72, 255))
    d = ImageDraw.Draw(img)
    for y in (0, 8, 16, 24):
        d.line([0, y, 31, y], fill=(132, 88, 50, 255))
    img.save(cp / "piso_madeira.png", "PNG")

    # Bioma_Vila
    bv = SPRITES / "Bioma_Vila"
    img = Image.new("RGBA", (32, 32), (155, 152, 148, 255))
    d = ImageDraw.Draw(img)
    d.rectangle([1, 1, 14, 14], fill=(172, 168, 164, 255), outline=(120, 118, 114, 255))
    d.rectangle([16, 1, 30, 14], fill=(165, 162, 158, 255), outline=(120, 118, 114, 255))
    d.rectangle([1, 16, 14, 30], fill=(162, 158, 154, 255), outline=(120, 118, 114, 255))
    d.rectangle([16, 16, 30, 30], fill=(175, 170, 166, 255), outline=(120, 118, 114, 255))
    img.save(bv / "calcamento_vila.png", "PNG")

    # Bioma_Montanha
    bm = SPRITES / "Bioma_Montanha"
    img = Image.new("RGBA", (32, 32), (112, 102, 88, 255))
    d = ImageDraw.Draw(img)
    d.ellipse([6, 8, 12, 13], fill=(95, 86, 74, 255))
    d.ellipse([20, 19, 27, 24], fill=(128, 118, 102, 255))
    img.save(bm / "solo_montanha.png", "PNG")

    # Bioma_Praia
    bp = SPRITES / "Bioma_Praia"
    img = Image.new("RGBA", (32, 32), (238, 214, 152, 255))
    d = ImageDraw.Draw(img)
    for pos in [(6, 7), (22, 15), (14, 24)]:
        d.point(pos, fill=(212, 184, 122, 255))
    img.save(bp / "areia_praia.png", "PNG")

    # Concha
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.pieslice([7, 8, 25, 26], 180, 360, fill=(250, 175, 195, 255), outline=(175, 95, 120, 255))
    d.ellipse([11, 20, 21, 25], fill=(250, 175, 195, 255))
    img.save(bp / "concha.png", "PNG")

    # Bioma_Mina
    bmina = SPRITES / "Bioma_Mina"
    img = Image.new("RGBA", (32, 32), (54, 48, 62, 255))
    d = ImageDraw.Draw(img)
    d.rectangle([4, 5, 8, 8], fill=(44, 38, 52, 255))
    d.rectangle([20, 18, 25, 22], fill=(64, 58, 74, 255))
    img.save(bmina / "piso_caverna.png", "PNG")

    img = Image.new("RGBA", (32, 32), (20, 18, 25, 255))
    d = ImageDraw.Draw(img)
    d.rectangle([3, 3, 28, 28], fill=(15, 12, 18, 255), outline=(95, 85, 105, 255), width=2)
    for y in (8, 14, 20, 26):
        d.line([7, y, 24, y], fill=(165, 122, 72, 255), width=2)
    d.line([7, 5, 7, 27], fill=(145, 102, 58, 255), width=2)
    d.line([24, 5, 24, 27], fill=(145, 102, 58, 255), width=2)
    img.save(bmina / "escada_descida.png", "PNG")

    # 8. UI_HUD Icons
    ui = SPRITES / "UI_HUD"
    tools = [
        ("icone_enxada", (165, 115, 65, 255), (185, 195, 210, 255)),
        ("icone_regador", (75, 155, 235, 255), (195, 215, 245, 255)),
        ("icone_machado", (155, 102, 55, 255), (210, 85, 65, 255)),
        ("icone_picareta", (155, 102, 55, 255), (175, 185, 200, 255)),
        ("icone_vara_pesca", (175, 125, 65, 255), (95, 205, 245, 255)),
    ]
    for tname, handle_col, head_col in tools:
        img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        d = ImageDraw.Draw(img)
        d.line([6, 26, 22, 10], fill=handle_col, width=4)
        d.polygon([(16, 6), (27, 8), (24, 18)], fill=head_col, outline=(40, 40, 50, 255))
        img.save(ui / f"{tname}.png", "PNG")


def generate_wav_sfx(path: Path, freq_start: float, freq_end: float, duration_sec: float, volume: float = 0.35):
    sample_rate = 22050
    n_samples = int(sample_rate * duration_sec)
    with wave.open(str(path), "w") as wf:
        wf.setnchannels(1)
        wf.setsampwidth(2)
        wf.setframerate(sample_rate)
        frames = bytearray()
        for i in range(n_samples):
            t = i / sample_rate
            progress = i / max(1, n_samples)
            freq = freq_start + (freq_end - freq_start) * progress
            env = (1.0 - progress)
            val = math.sin(2.0 * math.pi * freq * t) * volume * env
            sample = int(max(-32767, min(32767, val * 32767)))
            frames.extend(struct.pack("<h", sample))
        wf.writeframes(bytes(frames))


def generate_all_audio():
    generate_wav_sfx(AUDIO / "hoe_till.wav", 180, 95, 0.14)
    generate_wav_sfx(AUDIO / "water_splash.wav", 320, 480, 0.18)
    generate_wav_sfx(AUDIO / "wood_chop.wav", 150, 75, 0.15)
    generate_wav_sfx(AUDIO / "rock_mine.wav", 520, 220, 0.12)
    generate_wav_sfx(AUDIO / "harvest_pop.wav", 440, 880, 0.16)
    generate_wav_sfx(AUDIO / "coin_chime.wav", 660, 1320, 0.22)
    generate_wav_sfx(AUDIO / "step.wav", 120, 90, 0.06, 0.18)
    generate_wav_sfx(AUDIO / "sleep_jingle.wav", 330, 660, 0.45)


def generate_data_and_maps():
    crops_data = [
        {"id": "semente_nabo", "cropId": "nabo", "name": "Nabo de Yacanto", "daysToGrow": 3, "seedPrice": 20, "sellPrice": 65, "energyRestore": 28, "regrows": False},
        {"id": "semente_tomate", "cropId": "tomate", "name": "Tomate Serrano", "daysToGrow": 4, "seedPrice": 45, "sellPrice": 120, "energyRestore": 42, "regrows": True},
        {"id": "semente_milho", "cropId": "milho", "name": "Milho Dourado", "daysToGrow": 5, "seedPrice": 60, "sellPrice": 165, "energyRestore": 55, "regrows": True},
        {"id": "semente_abobora", "cropId": "abobora", "name": "Abóbora Imperial", "daysToGrow": 6, "seedPrice": 90, "sellPrice": 280, "energyRestore": 85, "regrows": False},
    ]
    (DATA / "crops_data.json").write_text(json.dumps(crops_data, indent=2, ensure_ascii=False), encoding="utf-8")

    npcs_data = [
        {"id": "NPC_01_Ferreiro", "name": "Bastião (Ferreiro)", "biome": "Vila", "x": 18, "y": 7, "role": "Blacksmith",
         "dialogues": [
             "Bem-vindo à Forja de Yacanto! Traga minérios da mina e moedas para aprimorar suas ferramentas.",
             "Uma picareta de cobre ou ferro quebra rochas na metade do tempo e economiza seu suor!"
         ]},
        {"id": "NPC_02_Prefeito", "name": "Dom Ramiro (Prefeito)", "biome": "Vila", "x": 12, "y": 10, "role": "Mayor",
         "dialogues": [
             "Olá, jovem fazendeiro! Seu avô tinha muito orgulho desta fazenda em Vila Yacanto.",
             "Converse com os moradores, plante na sua terra e explore a Montanha ao norte e a Praia ao sul!"
         ]},
        {"id": "NPC_03_Vendedora", "name": "Helena (Armazém & Sementes)", "biome": "Vila", "x": 6, "y": 7, "role": "Merchant",
         "dialogues": [
             "Seja bem-vindo ao Armazém da Vila! Tenho sementes frescas de Nabo, Tomate, Milho e Abóbora!",
             "Pressione [L] ou clique na Loja para comprar sementes ou vender sua colheita na hora!"
         ]},
        {"id": "NPC_04_Pescador", "name": "Velho Mateus (Pescador)", "biome": "Praia", "x": 13, "y": 11, "role": "Fisherman",
         "dialogues": [
             "Ahoy! O mar de Yacanto está cheio de robalos hoje. Use sua Vara de Pesca na beira da água!",
             "Conchas marinhas aparecem na areia toda manhã. Você pode vendê-las na caixa de remessa!"
         ]},
        {"id": "NPC_05_Mineiro", "name": "Gael (Explorador da Mina)", "biome": "Montanha", "x": 14, "y": 6, "role": "Miner",
         "dialogues": [
             "A entrada da Mina Subterrânea fica logo ali na encosta. Quebre rochas para achar a escada de descida!",
             "Quanto mais fundo você descer na mina, mais veios de Ferro e Ouro encontrará!"
         ]},
    ]
    (DATA / "npcs_data.json").write_text(json.dumps(npcs_data, indent=2, ensure_ascii=False), encoding="utf-8")

    # Scenes descriptors & Maps
    scenes_meta = {
        "Main": {"name": "Main", "title": "Vila Yacanto — Menu Principal", "entryScene": "Fazenda"},
        "Fazenda": {"name": "Fazenda", "title": "Fazenda Recanto do Vale", "width": 24, "height": 16,
                    "portals": [
                        {"x": 5, "y": 4, "targetScene": "Casa", "targetX": 7, "targetY": 10, "label": "Entrar na Casa"},
                        {"x": 23, "y": 8, "targetScene": "Vila", "targetX": 1, "targetY": 8, "label": "Ir para Vila Yacanto ->"},
                        {"x": 12, "y": 0, "targetScene": "Montanha", "targetX": 12, "targetY": 14, "label": "^ Subir para Montanha"}
                    ]},
        "Casa": {"name": "Casa", "title": "Interior da Casa da Fazenda", "width": 14, "height": 12,
                 "portals": [
                     {"x": 7, "y": 11, "targetScene": "Fazenda", "targetX": 5, "targetY": 5, "label": "Sair para a Fazenda"}
                 ]},
        "Vila": {"name": "Vila", "title": "Praça Central de Vila Yacanto", "width": 24, "height": 16,
                 "portals": [
                     {"x": 0, "y": 8, "targetScene": "Fazenda", "targetX": 22, "targetY": 8, "label": "<- Voltar para Fazenda"},
                     {"x": 12, "y": 0, "targetScene": "Montanha", "targetX": 12, "targetY": 14, "label": "^ Ir para Montanha"},
                     {"x": 12, "y": 15, "targetScene": "Praia", "targetX": 12, "targetY": 1, "label": "v Descer para Praia"}
                 ]},
        "Montanha": {"name": "Montanha", "title": "Serras de Yacanto & Entrada da Mina", "width": 24, "height": 16,
                     "portals": [
                         {"x": 12, "y": 15, "targetScene": "Fazenda", "targetX": 12, "targetY": 1, "label": "v Voltar para Fazenda"},
                         {"x": 16, "y": 3, "targetScene": "Mina", "targetX": 10, "targetY": 2, "label": "Entrar na Mina Subterrânea"}
                     ]},
        "Praia": {"name": "Praia", "title": "Praia e Píer de Vila Yacanto", "width": 24, "height": 16,
                  "portals": [
                      {"x": 12, "y": 0, "targetScene": "Vila", "targetX": 12, "targetY": 14, "label": "^ Voltar para Vila"}
                  ]},
        "Mina": {"name": "Mina", "title": "Mina Subterrânea de Yacanto", "width": 20, "height": 14,
                 "portals": [
                     {"x": 10, "y": 1, "targetScene": "Montanha", "targetX": 16, "targetY": 4, "label": "Subir para a Superfície"}
                 ]},
    }
    for sname, sdata in scenes_meta.items():
        (SCENES / sname / f"{sname}.scene.json").write_text(json.dumps(sdata, indent=2, ensure_ascii=False), encoding="utf-8")
        (MAPS / f"{sname.lower()}_map.json").write_text(json.dumps(sdata, indent=2, ensure_ascii=False), encoding="utf-8")


if __name__ == "__main__":
    generate_all_sprites()
    generate_all_audio()
    generate_data_and_maps()
    print("[OK] Todos os sprites PNG, áudios WAV, mapas JSON e cenas de Vila Yacanto foram gerados com sucesso!")
