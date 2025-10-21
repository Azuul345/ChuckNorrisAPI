using System.Text.Json;

namespace ChuckNorrisAPI
{
    internal class Program
    {
        //add async and Task to let the program know we will have to wait
        static async Task Main(string[] args)
        {
            //class made for web requests - HttpClient 
            HttpClient client = new HttpClient();
            string apiUrl = "https://api.chucknorris.io/jokes/random";


            Console.WriteLine("Fetching a random joke");

            // await waits for the response to get there before continuing. / Get = requesting 
            var response = await client.GetAsync(apiUrl);

            //make sure we get valid respond from the site /  200 status code
            response.EnsureSuccessStatusCode();

            //wait for answer (all categories) and convert to string from json
            string json = await response.Content.ReadAsStringAsync();


            //make sure spelling is correct in property with the json value on the website.
            //Deserialaze taking all the values from the json website values. / Convert from json to class or other way around 
            var joke = JsonSerializer.Deserialize<Joke>(json);



            Console.WriteLine(joke.value);


            List<Joke> listOfJokes = new();


            Console.ReadKey();
        }
    }
}
