namespace ChuckNorrisAPI
{
    internal class Joke
    {
        public string icon_url { get; set; }
        public string id { get; set; }

        public string url { get; set; }

        public string value { get; set; }

        public Joke(string Icon_url, string Id, string Url, string Value)
        {
            icon_url = Icon_url;
            id = Id;
            url = Url;
            value = Value;
        }
    }
}
