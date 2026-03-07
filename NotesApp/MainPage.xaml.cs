namespace NotesApp
{
    public partial class MainPage : ContentPage
    {
        string caminho = FileSystem.AppDataDirectory;
        string arquivo = "arquivo.txt";

        public MainPage()
        {
            InitializeComponent();

            if (File.Exists((Path.Combine(caminho, arquivo)))){             
                string conteudo = File.ReadAllText(Path.Combine(caminho, arquivo));
                ArquivoEditor.Text = conteudo;
            }
        }


        private void LimparButton_Clicked(object sender, EventArgs e)
        {
            ArquivoEditor.Text = "";
        }

        private void GravarButton_Clicked(object sender, EventArgs e)
        {
            string texto = ArquivoEditor.Text;
            string caminho = FileSystem.AppDataDirectory;
            string arquivo = "arquivo.txt";
            File.WriteAllText(Path.Combine(caminho,arquivo),texto);
            
        }

        private void LerButton_Clicked(object sender, EventArgs e)
        {
         
        }

        private void DeletarButton_Clicked(object sender, EventArgs e)
        {
            File.Delete(Path.Combine(caminho, arquivo));
        }
    }
}
