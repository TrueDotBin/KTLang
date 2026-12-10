using KTLang.Runtime.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Runtime.Modules
{
    /// <summary>
    /// A built-in module for manipulating strings.
    /// </summary>
    public sealed class StringModule : KTLangModule
    {
        /// <inheritdoc/>
        public override string Name { get; } = "string";

        /// <inheritdoc/>
        public override void Register()
        {
            Environment.Define("repeat", new KTLangFunction(Repeat), true);
            Environment.Define("upper", new KTLangFunction(Upper), true);
            Environment.Define("lower", new KTLangFunction(Lower), true);
            Environment.Define("reverse", new KTLangFunction(Reverse), true);
            Environment.Define("contains", new KTLangFunction(Contains), true);
            Environment.Define("replace", new KTLangFunction(Replace), true);
            Environment.Define("endsWith", new KTLangFunction(EndsWith), true);
            Environment.Define("startsWith", new KTLangFunction(StartsWith), true);
            Environment.Define("trim", new KTLangFunction(Trim), true);
            Environment.Define("split", new KTLangFunction(Split), true);
            Environment.Define("join", new KTLangFunction(Join), true);
        }

        private KTLangString Join(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("string.join", 1, args.Count);

            var first = args[0];
            var second = args.Count > 1 ? args[1] : new KTLangString(" ");

            if (first is KTLangArray target &&
                second is KTLangString separator)
            {
                var joined = string.Join(separator.Value, target.GetList());
                return new(joined);
            }

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.join",
                "an array, and optionally a second string",
                first, second
            );
        }

        private KTLangArray Split(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("string.split", 1, args.Count);

            var first = args[0];
            var second = args.Count > 1 ? args[1] : new KTLangString(" ");

            if (first is KTLangString target &&
                second is KTLangString separator)
            {
                var arr = new KTLangArray();
                var split = target.Value.Split(separator.Value);

                foreach (var item in split)
                {
                    arr.Push(new KTLangString(item));
                }

                return arr;
            }

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.repeat",
                "a string, and optionally a second string",
                first, second
            );
        }

        private KTLangString Repeat(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 2)
                throw KTLangErrorThrower.Arg.Missing("string.repeat", 2, args.Count);

            var first = args[0];
            var second = args[1];

            if (first is KTLangString target &&
                second is KTLangNumber amount)
            {
                var repeated = Enumerable.Repeat(target.Value, (int)amount.Value);
                var concat = string.Concat(repeated);

                return new(concat);
            }

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.repeat",
                "a string and a number",
                first, second
            );
        }

        private KTLangString Upper(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("string.upper", 1, args.Count);

            var first = args.First();

            if (first is KTLangString target)
                return new(target.Value.ToUpperInvariant());

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.upper",
                "string",
                first
            );
        }

        private KTLangString Lower(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("string.lower", 1, args.Count);

            var first = args.First();

            if (first is KTLangString target)
                return new(target.Value.ToLowerInvariant());

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.lower",
                "string",
                first
            );
        }

        private KTLangString Trim(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("string.trim", 1, args.Count);

            var first = args[0];
            var second = args.Count > 1 ? args[1] : new KTLangString(" ");

            if (first is KTLangString target &&
                second is KTLangString trimChar)
            {
                var trimmed = new string(target.Value.Trim(trimChar.Value));
                return new(trimmed);
            }

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.trim",
                "string",
                first
            );
        }

        private KTLangString Reverse(List<KTLangType?> args, IHost _)
        {
            if (args.Count == 0)
                throw KTLangErrorThrower.Arg.Missing("string.reverse", 1, args.Count);

            var first = args.First();

            if (first is KTLangString target)
            {
                var reversed = new string(target.Value.Reverse().ToArray());
                return new(reversed);
            }

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.reverse",
                "string",
                first
            );
        }

        private KTLangBoolean Contains(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 2)
                throw KTLangErrorThrower.Arg.Missing("string.contains", 2, args.Count);

            var first = args[0];
            var second = args[1];

            if (first is KTLangString target &&
                second is KTLangString value)
                return new(target.Value.Contains(value.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.contains",
                "two strings",
                first, second
            );
        }

        private KTLangBoolean EndsWith(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 2)
                throw KTLangErrorThrower.Arg.Missing("string.endsWith", 2, args.Count);

            var first = args[0];
            var second = args[1];

            if (first is KTLangString target &&
                second is KTLangString value)
                return new(target.Value.EndsWith(value.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.endsWith",
                "two strings",
                first, second
            );
        }

        private KTLangBoolean StartsWith(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 2)
                throw KTLangErrorThrower.Arg.Missing("string.startsWith", 2, args.Count);

            var first = args[0];
            var second = args[1];

            if (first is KTLangString target &&
                second is KTLangString value)
                return new(target.Value.StartsWith(value.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.startsWith",
                "two strings",
                first, second
            );
        }

        private KTLangString Replace(List<KTLangType?> args, IHost _)
        {
            if (args.Count < 3)
                throw KTLangErrorThrower.Arg.Missing("string.replace", 3, args.Count);

            var first = args[0];
            var second = args[1];
            var third = args[2];

            if (first is KTLangString target &&
                second is KTLangString oldStr &&
                third is KTLangString newStr)
                return new(target.Value.Replace(oldStr.Value, newStr.Value));

            throw KTLangErrorThrower.Arg.TypeMismatch
            (
                "string.replace",
                "three strings",
                first, second, third
            );
        }
    }
}
