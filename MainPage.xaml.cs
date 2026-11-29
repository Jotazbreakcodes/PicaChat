using Microsoft.Maui.Controls.Shapes;

namespace ChatPrivado;

public partial class MainPage : ContentPage
{
	GerenciadorConversas gerenciador = new GerenciadorConversas();
	Conversa conversaAtual = new Conversa("Karina");
	public MainPage()
	{
		InitializeComponent();
		ReceberMensagem("Olá, como você está?");
		foreach (var mensagem in conversaAtual.ObterMensagens())
		{
			System.Console.WriteLine(mensagem.Texto);
			AdicionarMensagem(mensagem);
		}
		gerenciador.AdicionarConversa(conversaAtual);
	}

	private void Enviar(object sender, EventArgs e)
	{

		string mensagem = Mensagem.Text;

		if (string.IsNullOrWhiteSpace(mensagem))
		{
			return;
		}

		var novaMensagem = new Mensagem(mensagem, true, DateTime.Now);
		conversaAtual.AdicionarMensagem(novaMensagem);
		AdicionarMensagem(novaMensagem);

		Mensagem.Text = "";


	}

	private void ReceberMensagem(string mensagem)
	{
		var mensagemRecebida = new Mensagem(mensagem, false, DateTime.Now);
		conversaAtual.AdicionarMensagem(mensagemRecebida);


	}

	private void SimularRecebimento(object sender, EventArgs e)
	{
		ReceberMensagem("Teste");
	}

	private async void AdicionarMensagem(Mensagem mensagem)
	{
		Color cor;
		LayoutOptions alinhamento;
		Thickness margem;

		// if (mensagem.EnviadaPorMim)
		// {
		// 	cor = Color.FromArgb("#8064D8");
		// 	alinhamento = LayoutOptions.End;
		// }
		// else
		// {
		// 	cor = Color.FromArgb("#303746");
		// 	alinhamento = LayoutOptions.Start;
		// }

		cor = mensagem.EnviadaPorMim ? Color.FromArgb("#8064D8") : Color.FromArgb("#303746");
		alinhamento = mensagem.EnviadaPorMim ? LayoutOptions.End : LayoutOptions.Start;
		margem = mensagem.EnviadaPorMim ? new Thickness(0, 0, 20, 0) : new Thickness(20, 0, 0, 0);

		BoasVindas.IsVisible = false;

		ListaMensagens.Children.Add(
		new Border
		{

			HorizontalOptions = alinhamento,
			MaximumWidthRequest = 300,
			Margin = margem,
			BackgroundColor = cor,
			StrokeShape = new RoundRectangle
			{
				CornerRadius = 12
			},

			Padding = new Thickness(10),

			Content = new VerticalStackLayout
			{
				Children =
				{
					 new Label
					{
						Text = mensagem.Texto,
						HorizontalOptions = LayoutOptions.Start
					},

					new Label
					{
						Text = mensagem.Data.ToString("HH:mm"),
						FontSize= 10,
						TextColor= Colors.LightGray,
						HorizontalOptions = LayoutOptions.End
					}
				}
			}
		}
		);

		await Scroll.ScrollToAsync(
	ListaMensagens,
	ScrollToPosition.End,
	true
);
	}

}