using KTLang.Exceptions;
using KTLang.Runtime.Errors;
using KTLang.Runtime.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Runtime
{
    /// <summary>
    /// Helper methods for throwing errors.
    /// </summary>
    public static class KTLangErrorThrower
    {
        /// <summary>
        /// Argument errors.
        /// </summary>
        public static class Arg
        {
            /// <summary>
            /// Creates a new <see cref="KTLangError"/> for missing arguments.
            /// </summary>
            public static KTLangThrownException Missing(string function, int expected, int actual)
            {
                var error = new KTLangError(ErrorCodes.Arg.Missing, $"Function '{function}' expected {expected} argument(s), but got {actual}");
                error.Fields["function"] = new KTLangString(function);
                error.Fields["expected"] = new KTLangNumber(expected);
                error.Fields["actual"] = new KTLangNumber(actual);

                return new(error);
            }

            /// <summary>
            /// Creates a new <see cref="KTLangError"/> for an argument type mismatch.
            /// </summary>
            public static KTLangThrownException TypeMismatch(string function, string expected, params KTLangType?[] actual)
            {
                var actualNames = new List<KTLangString>();

                foreach (var item in actual)
                    actualNames.Add(new KTLangString(item?.GetType().Name ?? "null"));

                var actualNamesString = actualNames.Select(s => s.Value);
                var joined = string.Join(", ", actualNamesString);

                var error = new KTLangError(ErrorCodes.Arg.TypeMismatch, $"Function '{function}' expected {expected}, but got {joined}");
                error.Fields["function"] = new KTLangString(function);
                error.Fields["expected"] = new KTLangString(expected);
                error.Fields["actual"] = new KTLangArray(actualNames);

                return new(error);
            }


            /// <summary>
            /// Creates a new <see cref="KTLangError"/> for an argument type mismatch.
            /// </summary>
            public static KTLangThrownException TypeMismatch(string function, string expected, KTLangType? actual)
            {
                var actualName = actual?.GetType().Name ?? "null";

                var error = new KTLangError(ErrorCodes.Arg.TypeMismatch, $"Function '{function}' expected {expected} type, but got {actualName}");
                error.Fields["function"] = new KTLangString(function);
                error.Fields["expected"] = new KTLangString(expected);
                error.Fields["actual"] = new KTLangString(actualName);

                return new(error);
            }

            /// <summary>
            /// Creates a new <see cref="KTLangError"/> for an argument that wasn't valid for the function.
            /// </summary>
            public static KTLangThrownException? Invalid(string function, string reason)
            {
                var error = new KTLangError(ErrorCodes.Arg.Invalid, $"Argument for '{function}' was not valid: {reason}");
                error.Fields["function"] = new KTLangString(function);
                error.Fields["reason"] = new KTLangString(reason);

                return new(error);
            }
        }
    }
}
