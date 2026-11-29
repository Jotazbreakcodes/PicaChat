namespace ChatPrivado;

public class GerenciadorMensagens
{
    private readonly List<Mensagem> mensagens = new List<Mensagem>();


    public void AdicionarMensagem(Mensagem mensagem) => mensagens.Add(mensagem);

    public IReadOnlyList<Mensagem> ObterMensagens() => mensagens.AsReadOnly();

    public int TotalMensagens => mensagens.Count;

}