namespace ChatPrivado;

public class Mensagem
{
    public string Texto { get; set; }
    public bool EnviadaPorMim { get; set; }
    public DateTime Data { get; set; }

    public Mensagem(string texto, bool enviado, DateTime data)
    {
        Texto = texto;
        EnviadaPorMim = enviado;
        Data = data;
    }

}