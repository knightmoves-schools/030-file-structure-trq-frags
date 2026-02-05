namespace KnightMoves.KnightLight.Pet;

public class Trainer
{
    public string Listen(Animal[] animals)
    {
        string sounds = "";
        foreach (var animal in animals)
        {
            sounds += animal.Say() + ", ";
        }
        return sounds;
    }
}
