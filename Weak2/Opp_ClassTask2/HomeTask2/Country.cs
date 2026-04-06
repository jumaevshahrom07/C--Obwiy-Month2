using System;

namespace HomeTask2;

public class Country
{
    string _name = "";
    string _capital = "";
    int _population;
    string _officialLanguage = "";

    public Country(string name, string capital, int population, string officialLanguage)
    {
        _name = name;
        _capital = capital;
        _population = population;
        _officialLanguage = officialLanguage;
    }

    public void SetName(string name)
    {
        _name = name;
    }

    public string GetName()
    {
        return _name;
    }

    public void SetCapital(string capital)
    {
        _capital = capital;
    }

    public string GetCapital()
    {
        return _capital;
    }

    public void SetPopulation(int population)
    {
        _population = population;
    }

    public int GetPopulation()
    {
        return _population;
    }

    public void SetOfficialLanguage(string officialLanguage)
    {
        _officialLanguage = officialLanguage;
    }

    public string GetOfficialLanguage()
    {
        return _officialLanguage;
    }

    public string GetFullInfo()
    {
        return $"My name is {_name}.My capital is {_capital}.Population of my country is {_population} and the Official Language is Tajik";
    }
}
