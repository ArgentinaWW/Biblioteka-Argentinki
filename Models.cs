namespace LibraryApp
{
    internal sealed class ComboItem
    {
        public int Id { get; private set; }
        public string Text { get; private set; }

        public ComboItem(int id, string text)
        {
            Id = id;
            Text = text;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}
