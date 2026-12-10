using KTLang.Runtime.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Runtime.Modules
{
    /// <summary>
    /// A built-in module for mathematical operations.
    /// </summary>
    public sealed class MathModule : KTLangModule
    {
        /// <inheritdoc/>
        public override string Name { get; } = "math";

        /// <inheritdoc/>
        public override void Register()
        {
            Environment.Define("PI", new KTLangNumber(Math.PI), true);
            Environment.Define("TAU", new KTLangNumber(Math.Tau), true);
            Environment.Define("E", new KTLangNumber(Math.E), true);
            Environment.Define("INF", new KTLangNumber(double.PositiveInfinity), true);
            Environment.Define("NEGINF", new KTLangNumber(double.NegativeInfinity), true);
            Environment.Define("NAN", new KTLangNumber(double.NaN), true);

            Environment.Define("sqrt", new KTLangFunction(SquareRoot), true);
            Environment.Define("abs", new KTLangFunction(Absolute), true);
            Environment.Define("floor", new KTLangFunction(Floor), true);
            Environment.Define("ceil", new KTLangFunction(Ceiling), true);
            Environment.Define("round", new KTLangFunction(Round), true);
            Environment.Define("pow", new KTLangFunction(Power), true);
            Environment.Define("min", new KTLangFunction(Min), true);
            Environment.Define("max", new KTLangFunction(Max), true);
            Environment.Define("clamp", new KTLangFunction(Clamp), true);
        }

        private static KTLangNumber SquareRoot(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("math.sqrt", 1, args.Count);

            var first = args.First();

            if (first is KTLangNumber number)
                return new(Math.Sqrt(number.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.sqrti",
                "number",
                first
            );
        }

        private static KTLangNumber Absolute(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("math.abs", 1, args.Count);

            var first = args.First();

            if (first is KTLangNumber number)
                return new(Math.Abs(number.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.abs",
                "number",
                first
            );
        }

        private static KTLangNumber Floor(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("math.floor", 1, args.Count);

            var first = args.First();

            if (first is KTLangNumber number)
                return new(Math.Floor(number.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.floor",
                "number",
                first
            );
        }

        private static KTLangNumber Ceiling(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("math.ceil", 1, args.Count);

            var first = args.First();

            if (first is KTLangNumber number)
                return new(Math.Ceiling(number.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.ceil",
                "number",
                first
            );
        }

        private static KTLangNumber Round(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("math.round", 2, args.Count);

            var first = args.First();

            if (first is KTLangNumber number)
                return new(Math.Round(number.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.round",
                "number",
                first
            );
        }

        private static KTLangNumber Power(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 2)
                throw KTLangErrorThrower.Arg.Missing("math.pow", 2, args.Count);

            var first = args[0];
            var second = args[1];

            if (first is KTLangNumber firstNum && second is KTLangNumber power)
                return new(Math.Pow(firstNum.Value, power.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.pow",
                "two numbers",
                first, second
            );
        }

        private static KTLangNumber Min(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 2)
                throw KTLangErrorThrower.Arg.Missing("math.min", 2, args.Count);

            var first = args[0];
            var second = args[1];

            if (first is KTLangNumber firstNum && second is KTLangNumber secondNum)
                return new(Math.Min(firstNum.Value, secondNum.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.min",
                "two numbers",
                first, second
            );
        }

        private static KTLangNumber Max(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 2)
                throw KTLangErrorThrower.Arg.Missing("math.max", 2, args.Count);

            var first = args[0];
            var second = args[1];

            if (first is KTLangNumber firstNum && second is KTLangNumber secondNum)
                return new(Math.Max(firstNum.Value, secondNum.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.max",
                "two numbers",
                first, second
            );
        }

        private static KTLangNumber Clamp(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 3)
                throw KTLangErrorThrower.Arg.Missing("math.clamp", 3, args.Count);

            var first = args[0];
            var second = args[1];
            var third = args[2];

            if (first is KTLangNumber firstNum && second is KTLangNumber min && third is KTLangNumber max)
                return new(Math.Clamp(firstNum.Value, min.Value, max.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "math.clamp",
                "three numbers",
                first, second, third
            );
        }
    }
}
