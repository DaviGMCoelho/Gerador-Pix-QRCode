using QRCoder;
using System;
using System.IO;

public class PixQrCode
{
    /// <summary>
    /// Gera um QR Code a partir de um código PIX Copia e Cola e salva como imagem PNG.
    /// </summary>
    public static void GerarQrCode(string pixCopiaECola, string caminhoArquivo, int pixelsPorModulo = 20)
    {
        if (string.IsNullOrWhiteSpace(pixCopiaECola))
            throw new ArgumentException("O código PIX Copia e Cola não pode estar vazio.");

        // Garante que o diretório existe
        string? pasta = Path.GetDirectoryName(caminhoArquivo);
        if (!string.IsNullOrEmpty(pasta))
            Directory.CreateDirectory(pasta);

        using (var qrGenerator = new QRCodeGenerator())
        {
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(pixCopiaECola.Trim(), QRCodeGenerator.ECCLevel.Q);
            using (var qrCode = new PngByteQRCode(qrCodeData))
            {
                byte[] qrCodeBytes = qrCode.GetGraphic(pixelsPorModulo);
                File.WriteAllBytes(caminhoArquivo, qrCodeBytes);
            }
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Cole aqui o código PIX (Copia e Cola):");
        string pixCopiaECola = Console.ReadLine();

        Console.WriteLine("Digite o caminho completo onde deseja salvar o QR Code (ex: C:\\MeusQRCodes\\meu_pix.png):");
        string caminho_img = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(caminho_img))
        {
            Console.WriteLine("❌ Caminho inválido.");
            return;
        }

        try
        {
            GerarQrCode(pixCopiaECola, caminho_img);
            Console.WriteLine($"✅ QR Code gerado com sucesso em:\n{caminho_img}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro ao gerar QR Code: {ex.Message}");
        }
    }
}
