namespace ChatPrivado;

public class GerenciadorConversas
{
    private readonly List<Conversa> conversas = new List<Conversa>();


    public void AdicionarConversa(Conversa conversa) => conversas.Add(conversa);


    public IReadOnlyList<Conversa> ObterConversas() => conversas.AsReadOnly();

    public Conversa? ObterConversaPorNome(string nome)
    {
        return conversas.Find(c => c.NomeConversa == nome);
    }

    public int TotalConversas => conversas.Count;
}