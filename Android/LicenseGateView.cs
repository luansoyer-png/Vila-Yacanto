#if ANDROID
using System;
using System.Threading.Tasks;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Text;
using Android.Util;
using Android.Views;
using Android.Widget;
using VilaYacanto.Licensing;

namespace VilaYacanto.AndroidApp
{
    /// <summary>
    /// Tela nativa Android de cadastro e validação de licença de Vila Yacanto.
    /// Exibida antes do menu principal e antes de carregar qualquer save.
    /// </summary>
    internal class LicenseGateView : FrameLayout
    {
        private readonly Context _ctx;
        private readonly LicenseManager _manager;
        private readonly float _dp;

        private LinearLayout _card;
        private TextView _titleView;
        private TextView _subtitleView;
        private LinearLayout _loadingBox;
        private TextView _loadingText;
        private LinearLayout _formBox;
        private EditText _nameInput;
        private EditText _emailInput;
        private TextView _inlineErrorText;
        private Button _submitBtn;

        private LinearLayout _statusBox;
        private TextView _statusHeading;
        private TextView _statusBody;
        private Button _retryBtn;
        private Button _editBtn;
        private Button _buyBtn;

        private bool _isBusy;
        private bool _isApproved;
        private string _pendingName;
        private string _pendingEmail;

        public event Action<LicenseVerificationResult> OnLicenseApproved;

        public LicenseGateView(Context context, LicenseManager manager) : base(context)
        {
            _ctx = context;
            _manager = manager;
            _dp = context.Resources.DisplayMetrics.Density;

            SetBackgroundColor(Color.Rgb(18, 28, 20)); // Fundo floresta amazônica escuro
            Clickable = true;
            Focusable = true;

            BuildUi();
        }

        private int Dp(float value)
        {
            return (int)Math.Round(value * _dp);
        }

        private GradientDrawable MakeRoundedBox(Color fill, Color stroke, float radiusDp, float strokeDp)
        {
            GradientDrawable d = new GradientDrawable();
            d.SetColor(fill);
            d.SetCornerRadius(radiusDp * _dp);
            if (strokeDp > 0f)
                d.SetStroke(Dp(strokeDp), stroke);
            return d;
        }

        private Button MakeStyledButton(string label, Color bg, Color border)
        {
            Button btn = new Button(_ctx);
            btn.Text = label;
            btn.SetAllCaps(false);
            btn.SetTextColor(Color.Rgb(255, 248, 230));
            btn.SetTextSize(ComplexUnitType.Sp, 15f);
            btn.SetTypeface(Typeface.DefaultBold, TypefaceStyle.Bold);
            btn.Background = MakeRoundedBox(bg, border, 8f, 2f);
            btn.SetPadding(Dp(18), Dp(12), Dp(18), Dp(12));
            return btn;
        }

        private void BuildUi()
        {
            ScrollView scroll = new ScrollView(_ctx);
            scroll.FillViewport = true;

            LinearLayout centerWrap = new LinearLayout(_ctx);
            centerWrap.Orientation = Orientation.Vertical;
            centerWrap.SetGravity(GravityFlags.Center);
            centerWrap.SetPadding(Dp(24), Dp(18), Dp(24), Dp(18));

            // Painel principal em madeira amazônica com borda dourada
            _card = new LinearLayout(_ctx);
            _card.Orientation = Orientation.Vertical;
            _card.Background = MakeRoundedBox(Color.Rgb(46, 31, 20), Color.Rgb(198, 152, 66), 12f, 3f);
            _card.SetPadding(Dp(26), Dp(22), Dp(26), Dp(22));

            int maxCardW = Math.Min(_ctx.Resources.DisplayMetrics.WidthPixels - Dp(48), Dp(560));
            LinearLayout.LayoutParams cardLp = new LinearLayout.LayoutParams(maxCardW, ViewGroup.LayoutParams.WrapContent);
            cardLp.Gravity = GravityFlags.CenterHorizontal;

            // Cabeçalho Vila Yacanto
            _titleView = new TextView(_ctx);
            _titleView.Text = "Vila Yacanto — Licença Oficial";
            _titleView.SetTextColor(Color.Rgb(255, 218, 96));
            _titleView.SetTextSize(ComplexUnitType.Sp, 21f);
            _titleView.SetTypeface(Typeface.DefaultBold, TypefaceStyle.Bold);
            _titleView.Gravity = GravityFlags.CenterHorizontal;
            _card.AddView(_titleView);

            _subtitleView = new TextView(_ctx);
            _subtitleView.Text = "Informe o nome completo e o e-mail vinculados à sua licença.";
            _subtitleView.SetTextColor(Color.Rgb(236, 224, 196));
            _subtitleView.SetTextSize(ComplexUnitType.Sp, 13.5f);
            _subtitleView.Gravity = GravityFlags.CenterHorizontal;
            _subtitleView.SetPadding(0, Dp(6), 0, Dp(14));
            _card.AddView(_subtitleView);

            // 1. Estado de Carregamento / Verificação
            _loadingBox = new LinearLayout(_ctx);
            _loadingBox.Orientation = Orientation.Vertical;
            _loadingBox.SetGravity(GravityFlags.Center);
            _loadingBox.SetPadding(0, Dp(16), 0, Dp(16));
            _loadingBox.Visibility = ViewStates.Gone;

            ProgressBar spinner = new ProgressBar(_ctx);
            spinner.Indeterminate = true;
            _loadingBox.AddView(spinner, new LinearLayout.LayoutParams(Dp(44), Dp(44)));

            _loadingText = new TextView(_ctx);
            _loadingText.Text = "Verificando licença...";
            _loadingText.SetTextColor(Color.Rgb(245, 236, 212));
            _loadingText.SetTextSize(ComplexUnitType.Sp, 15f);
            _loadingText.SetPadding(0, Dp(12), 0, 0);
            _loadingText.Gravity = GravityFlags.CenterHorizontal;
            _loadingBox.AddView(_loadingText);
            _card.AddView(_loadingBox);

            // 2. Formulário de Cadastro / Correção
            _formBox = new LinearLayout(_ctx);
            _formBox.Orientation = Orientation.Vertical;

            TextView lblName = new TextView(_ctx);
            lblName.Text = "Nome completo";
            lblName.SetTextColor(Color.Rgb(245, 226, 178));
            lblName.SetTextSize(ComplexUnitType.Sp, 13.5f);
            lblName.SetTypeface(Typeface.DefaultBold, TypefaceStyle.Bold);
            _formBox.AddView(lblName);

            _nameInput = new EditText(_ctx);
            _nameInput.Hint = "Digite seu nome completo";
            _nameInput.SetHintTextColor(Color.Rgb(152, 138, 114));
            _nameInput.SetTextColor(Color.Rgb(255, 250, 240));
            _nameInput.SetTextSize(ComplexUnitType.Sp, 15.5f);
            _nameInput.InputType = InputTypes.ClassText | InputTypes.TextVariationPersonName | InputTypes.TextFlagCapWords;
            _nameInput.SetSingleLine(true);
            _nameInput.Background = MakeRoundedBox(Color.Rgb(28, 20, 14), Color.Rgb(138, 102, 56), 7f, 1.5f);
            _nameInput.SetPadding(Dp(12), Dp(10), Dp(12), Dp(10));
            LinearLayout.LayoutParams inputLp = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            inputLp.TopMargin = Dp(4);
            inputLp.BottomMargin = Dp(12);
            _formBox.AddView(_nameInput, inputLp);

            TextView lblEmail = new TextView(_ctx);
            lblEmail.Text = "E-mail";
            lblEmail.SetTextColor(Color.Rgb(245, 226, 178));
            lblEmail.SetTextSize(ComplexUnitType.Sp, 13.5f);
            lblEmail.SetTypeface(Typeface.DefaultBold, TypefaceStyle.Bold);
            _formBox.AddView(lblEmail);

            _emailInput = new EditText(_ctx);
            _emailInput.Hint = "seuemail@exemplo.com";
            _emailInput.SetHintTextColor(Color.Rgb(152, 138, 114));
            _emailInput.SetTextColor(Color.Rgb(255, 250, 240));
            _emailInput.SetTextSize(ComplexUnitType.Sp, 15.5f);
            _emailInput.InputType = InputTypes.ClassText | InputTypes.TextVariationEmailAddress;
            _emailInput.SetSingleLine(true);
            _emailInput.Background = MakeRoundedBox(Color.Rgb(28, 20, 14), Color.Rgb(138, 102, 56), 7f, 1.5f);
            _emailInput.SetPadding(Dp(12), Dp(10), Dp(12), Dp(10));
            LinearLayout.LayoutParams emailLp = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            emailLp.TopMargin = Dp(4);
            emailLp.BottomMargin = Dp(10);
            _formBox.AddView(_emailInput, emailLp);

            _inlineErrorText = new TextView(_ctx);
            _inlineErrorText.SetTextColor(Color.Rgb(255, 142, 126));
            _inlineErrorText.SetTextSize(ComplexUnitType.Sp, 13f);
            _inlineErrorText.SetPadding(0, 0, 0, Dp(10));
            _inlineErrorText.Visibility = ViewStates.Gone;
            _formBox.AddView(_inlineErrorText);

            _submitBtn = MakeStyledButton("Cadastrar e verificar licença", Color.Rgb(42, 134, 68), Color.Rgb(235, 202, 126));
            _submitBtn.Click += (s, e) => SubmitRegistration();
            _formBox.AddView(_submitBtn, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

            _card.AddView(_formBox);

            // 3. Tela de Bloqueio / Erro de Rede
            _statusBox = new LinearLayout(_ctx);
            _statusBox.Orientation = Orientation.Vertical;
            _statusBox.Visibility = ViewStates.Gone;

            _statusHeading = new TextView(_ctx);
            _statusHeading.SetTextColor(Color.Rgb(255, 150, 120));
            _statusHeading.SetTextSize(ComplexUnitType.Sp, 18f);
            _statusHeading.SetTypeface(Typeface.DefaultBold, TypefaceStyle.Bold);
            _statusHeading.Gravity = GravityFlags.CenterHorizontal;
            _statusHeading.SetPadding(0, Dp(4), 0, Dp(10));
            _statusBox.AddView(_statusHeading);

            _statusBody = new TextView(_ctx);
            _statusBody.SetTextColor(Color.Rgb(245, 236, 212));
            _statusBody.SetTextSize(ComplexUnitType.Sp, 14.5f);
            _statusBody.Gravity = GravityFlags.CenterHorizontal;
            _statusBody.SetPadding(Dp(6), 0, Dp(6), Dp(16));
            _statusBox.AddView(_statusBody);

            LinearLayout btnRow = new LinearLayout(_ctx);
            btnRow.Orientation = Orientation.Horizontal;
            btnRow.SetGravity(GravityFlags.Center);

            _retryBtn = MakeStyledButton("Tentar novamente", Color.Rgb(42, 134, 68), Color.Rgb(235, 202, 126));
            _retryBtn.Click += (s, e) => RetryCurrentVerification();

            _editBtn = MakeStyledButton("Corrigir cadastro", Color.Rgb(118, 78, 44), Color.Rgb(235, 202, 126));
            _editBtn.Click += (s, e) => ShowRegistrationForm(prefillCurrent: true);

            _buyBtn = MakeStyledButton("Comprar licença", Color.Rgb(176, 122, 34), Color.Rgb(255, 224, 136));
            _buyBtn.Click += (s, e) => OpenPurchaseLink();

            LinearLayout.LayoutParams bLp1 = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f);
            bLp1.RightMargin = Dp(8);
            LinearLayout.LayoutParams bLp2 = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f);
            bLp2.RightMargin = Dp(8);
            LinearLayout.LayoutParams bLp3 = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f);

            btnRow.AddView(_retryBtn, bLp1);
            btnRow.AddView(_editBtn, bLp2);
            btnRow.AddView(_buyBtn, bLp3);
            _statusBox.AddView(btnRow, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

            _card.AddView(_statusBox);

            centerWrap.AddView(_card, cardLp);
            scroll.AddView(centerWrap, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
            AddView(scroll, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
        }

        /// <summary>
        /// Inicia o fluxo de licença ao abrir o APK:
        /// - Se já houver cadastro salvo, consulta imediatamente o serviço oficial.
        /// - Caso contrário, exibe a tela de cadastro inicial.
        /// </summary>
        public void BeginStartupCheck()
        {
            LicenseVerificationResult localRes;
            bool requiresUpdateReval;
            if (_manager.TryAuthorizeLocally(out localRes, out requiresUpdateReval))
            {
                HandleVerificationResult(localRes);
                return;
            }

            if (_manager.HasSavedRegistration)
            {
                _pendingName = _manager.SavedRegistration.FullName;
                _pendingEmail = _manager.SavedRegistration.Email;
                _nameInput.Text = _pendingName;
                _emailInput.Text = _pendingEmail;
                if (requiresUpdateReval)
                    _subtitleView.Text = "Esta atualização exige uma nova verificação online da sua licença.";
                RunVerificationAsync(_pendingName, _pendingEmail, allowOfflineGrace: !requiresUpdateReval);
            }
            else
            {
                ShowRegistrationForm(prefillCurrent: false);
            }
        }

        private void ShowRegistrationForm(bool prefillCurrent, string inlineError = null)
        {
            _loadingBox.Visibility = ViewStates.Gone;
            _statusBox.Visibility = ViewStates.Gone;
            _formBox.Visibility = ViewStates.Visible;
            _subtitleView.Visibility = ViewStates.Visible;

            if (prefillCurrent)
            {
                if (!string.IsNullOrEmpty(_pendingName)) _nameInput.Text = _pendingName;
                if (!string.IsNullOrEmpty(_pendingEmail)) _emailInput.Text = _pendingEmail;
            }

            if (!string.IsNullOrWhiteSpace(inlineError))
            {
                _inlineErrorText.Text = inlineError;
                _inlineErrorText.Visibility = ViewStates.Visible;
            }
            else
            {
                _inlineErrorText.Visibility = ViewStates.Gone;
            }
        }

        private void ShowLoading(string message)
        {
            _formBox.Visibility = ViewStates.Gone;
            _statusBox.Visibility = ViewStates.Gone;
            _subtitleView.Visibility = ViewStates.Gone;
            _loadingText.Text = message;
            _loadingBox.Visibility = ViewStates.Visible;
        }

        private void ShowDeniedScreen(string customMessage = null)
        {
            _formBox.Visibility = ViewStates.Gone;
            _loadingBox.Visibility = ViewStates.Gone;
            _subtitleView.Visibility = ViewStates.Gone;
            _statusBox.Visibility = ViewStates.Visible;

            _statusHeading.Text = "Licença não encontrada";
            _statusHeading.SetTextColor(Color.Rgb(255, 146, 120));
            _statusBody.Text =
                "Não encontramos uma licença ativa vinculada ao nome e e-mail informados.\n\n" +
                "Para jogar Vila Yacanto, adquira uma licença ou entre em contato com o responsável pelo jogo.";

            _buyBtn.Visibility = ViewStates.Visible;
            _editBtn.Visibility = ViewStates.Visible;
            _retryBtn.Visibility = ViewStates.Visible;
        }

        private void ShowNetworkErrorScreen(string message)
        {
            _formBox.Visibility = ViewStates.Gone;
            _loadingBox.Visibility = ViewStates.Gone;
            _subtitleView.Visibility = ViewStates.Gone;
            _statusBox.Visibility = ViewStates.Visible;

            _statusHeading.Text = "Não foi possível verificar a autorização";
            _statusHeading.SetTextColor(Color.Rgb(255, 214, 108));
            _statusBody.Text = (string.IsNullOrWhiteSpace(message)
                ? "Sem conexão com a internet no momento.\n\nVerifique sua conexão e tente novamente."
                : message);

            // Nunca exibir botão de compra quando for apenas falha de internet!
            _buyBtn.Visibility = ViewStates.Gone;
            _editBtn.Visibility = ViewStates.Visible;
            _retryBtn.Visibility = ViewStates.Visible;
        }

        private void SubmitRegistration()
        {
            if (_isBusy || _isApproved) return;

            string name = (_nameInput.Text ?? "").Trim();
            string email = (_emailInput.Text ?? "").Trim();

            if (name.Length < 2)
            {
                ShowRegistrationForm(false, "Informe seu nome completo para continuar.");
                return;
            }

            if (!LicenseManager.IsValidEmailFormat(email))
            {
                ShowRegistrationForm(false, "Endereço de e-mail inválido. Confira e tente novamente.");
                return;
            }

            _pendingName = name;
            _pendingEmail = email;
            RunVerificationAsync(name, email, allowOfflineGrace: false);
        }

        private void RetryCurrentVerification()
        {
            if (_isBusy || _isApproved) return;

            string name = !string.IsNullOrWhiteSpace(_pendingName)
                ? _pendingName
                : (_manager.HasSavedRegistration ? _manager.SavedRegistration.FullName : "");
            string email = !string.IsNullOrWhiteSpace(_pendingEmail)
                ? _pendingEmail
                : (_manager.HasSavedRegistration ? _manager.SavedRegistration.Email : "");

            if (string.IsNullOrWhiteSpace(name) || !LicenseManager.IsValidEmailFormat(email))
            {
                ShowRegistrationForm(true, "Informe seu nome completo e e-mail.");
                return;
            }

            RunVerificationAsync(name, email, allowOfflineGrace: _manager.HasSavedRegistration);
        }

        private void RunVerificationAsync(string name, string email, bool allowOfflineGrace)
        {
            if (_isBusy || _isApproved) return;
            _isBusy = true;
            ShowLoading("Conectando ao serviço oficial de licenças...");

            Task.Run(async () =>
            {
                LicenseVerificationResult result = await _manager.VerifyLicenseAsync(name, email, allowOfflineGrace);
                Post(() => HandleVerificationResult(result));
            });
        }

        private void HandleVerificationResult(LicenseVerificationResult result)
        {
            _isBusy = false;
            if (result == null)
            {
                ShowNetworkErrorScreen("Não foi possível verificar sua licença. Tente novamente.");
                return;
            }

            if (result.Authorized && result.Status == LicenseVerificationStatus.Approved)
            {
                _isApproved = true;
                string welcome = "Licença confirmada — Bem-vindo(a), " + (result.DisplayName ?? "Jogador") + "!";
                Toast.MakeText(_ctx, welcome, ToastLength.Short).Show();
                Visibility = ViewStates.Gone;
                if (OnLicenseApproved != null)
                    OnLicenseApproved(result);
                return;
            }

            switch (result.Status)
            {
                case LicenseVerificationStatus.Denied:
                    ShowDeniedScreen(result.Message);
                    break;

                case LicenseVerificationStatus.NetworkError:
                case LicenseVerificationStatus.ServerError:
                case LicenseVerificationStatus.RateLimited:
                case LicenseVerificationStatus.NotConfigured:
                    ShowNetworkErrorScreen(result.Message);
                    break;

                case LicenseVerificationStatus.InvalidInput:
                default:
                    ShowRegistrationForm(true, result.Message);
                    break;
            }
        }

        private void OpenPurchaseLink()
        {
            if (!_manager.HasValidPurchaseUrl())
            {
                Toast.MakeText(_ctx, "Link oficial de compra ainda não configurado. Entre em contato com o responsável pelo Vila Yacanto.", ToastLength.Long).Show();
                return;
            }

            try
            {
                Intent intent = new Intent(Intent.ActionView, global::Android.Net.Uri.Parse(_manager.Config.PurchaseUrl.Trim()));
                intent.AddFlags(ActivityFlags.NewTask);
                _ctx.StartActivity(intent);
            }
            catch
            {
                Toast.MakeText(_ctx, "Não foi possível abrir o navegador no aparelho.", ToastLength.Short).Show();
            }
        }
    }
}
#endif
