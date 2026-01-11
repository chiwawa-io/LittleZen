using UnityEngine;

public class MathProblemGenerator
{
    public struct Problem
    {
        public int NumberA;
        public int NumberB;
        public int CorrectAnswer;
        public Operators Operator;
    }

    public enum Operators
    {
        Add,
        Sub,
        Mul,
        Div,
    }
    
    private readonly MathLevelConfig _config;

    public MathProblemGenerator(MathLevelConfig config)
    {
        _config = config;
    }

    public Problem GenerateAddition()
    {
        var p = new Problem();
        p.NumberA = Random.Range(1, _config.MaxNumber);
        p.NumberB = Random.Range(1, _config.MaxNumber);
        p.Operator = Operators.Add;
        p.CorrectAnswer = p.NumberA + p.NumberB;
        return p;
    }

    public Problem GenerateSubtraction()
    {
        var p = new Problem();
        p.NumberA = Random.Range(1, _config.MaxNumber);
        p.NumberB = Random.Range(1, _config.MaxNumber);
        p.Operator = Operators.Sub;
        p.CorrectAnswer = p.NumberA - p.NumberB;
        return p;
    }

    public Problem GenerateMultiplication()
    {
        var p = new Problem();
        p.NumberA = Random.Range(1, _config.MaxNumber);
        p.NumberB = Random.Range(1, _config.MaxNumber);
        p.Operator = Operators.Mul;
        p.CorrectAnswer = p.NumberA * p.NumberB;
        return p;
    }

    public Problem GenerateDivision()
    {
        var p = new Problem();
        p.NumberA = Random.Range(1, _config.MaxNumber);
        p.NumberB = Random.Range(1, _config.MaxNumber);
        p.Operator = Operators.Div;
        p.CorrectAnswer = p.NumberA / p.NumberB;
        return p;
    }
}
