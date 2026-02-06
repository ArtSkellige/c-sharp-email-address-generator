// Employee Email Generator that displays formatted email addresses for corporate and external staff

string[,] corporate =
{
    {"Robert", "Bavin"}, {"Simon", "Bright"},
    {"Kim", "Sinclair"}, {"Aashrita", "Kamath"},
    {"Sarah", "Delucchi"}, {"Sinan", "Ali"}
};

string[,] external =
{
    {"Vinnie", "Ashton"}, {"Cody", "Dysart"},
    {"Shay", "Lawrence"}, {"Daren", "Valdes"}
};

string externalDomain = "hayworth.com";

for (int i = 0; i < corporate.GetLength(0); i++)
{
    DisplayEmailAddress(corporate[i, 0], corporate[i, 1]);
}

for (int i = 0; i < external.GetLength(0); i++)
{
    DisplayEmailAddress(external[i, 0], external[i, 1], externalDomain);
}

void DisplayEmailAddress(string firstName, string lastName, string domain = "contoso.com")
{
    firstName = firstName.Substring(0, 2);
    Console.WriteLine($"{firstName.ToLower()}{lastName.ToLower()}@{domain}");
}