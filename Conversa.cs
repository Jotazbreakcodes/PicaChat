namespace ChatPrivado;


public class Conversa
{
    public string NomeConversa { get; }
    private readonly List<Mensagem> mensagens = new List<Mensagem>();

    public Conversa(string nomeConversa)
    {
        NomeConversa = nomeConversa;
    }

    public void AdicionarMensagem(Mensagem mensagem) => mensagens.Add(mensagem);

    public IReadOnlyList<Mensagem> ObterMensagens() => mensagens.AsReadOnly();

    public int TotalMensagens => mensagens.Count;
}