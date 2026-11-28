namespace Password_Generator.Generators;

internal interface IGenerator<out T>
{
    T Generate();
}
