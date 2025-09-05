/* Design a class heirarchy of your choice */

class Pet
{
    string Name { get; set; }

    public Pet(string name)
    {
        Name = name;
    }
}

class Beagle : Hound
{
    public Beagle(string name) : base(name)
    {

    }
}

class Terrier : Dog
{
    public Terrier(string name) : base(name)
    {

    }
}

class WelshTerrier : Terrier
{
    public WelshTerrier(string name) : base(name)
    {

    }
}

class Working : Dog
{
    public Working(string name) : base(name)
    {

    }
}

class Boxer : Working
{
    public Boxer(string name) : base(name)
    {

    }
}
