public class IphoneModel
{
    // Identificador único
    public int Id { get; set; }

    // Nome do iPhone
    public string Nome { get; set; } = string.Empty;

    // Preço do iPhone
    public decimal Preco { get; set; }

    // Marca (ex: Apple)
    public string Marca { get; set; } = string.Empty;

    // Sistema operacional (ex: iOS)
    public string SistemaOperacional { get; set; } = string.Empty;

    // Memória RAM (ex: 4GB)
    public string MemoriaRAM { get; set; } = string.Empty;

    // Cor do aparelho
    public string Cor { get; set; } = string.Empty;

    // Tamanho da tela (ex: 6.1")
    public string TamanhoTela { get; set; } = string.Empty;

    // URL ou caminho da imagem do produto
    public string ImagemProduto { get; set; } = string.Empty;

    // Armazenamento interno (ex: 128GB)
    public string Armazenamento { get; set; } = string.Empty;
}
