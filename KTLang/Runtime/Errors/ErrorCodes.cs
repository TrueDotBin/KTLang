using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Runtime.Errors
{
    /// <summary>
    /// Errors raised by the KTLang runtime.
    /// </summary>
    public static class ErrorCodes
    {
        /// <summary>
        /// Indicates that a script has called <c>throw</c>.
        /// </summary>
        public const string Custom = "custom";

        /// <summary>
        /// Argument errors.
        /// </summary>
        public static class Arg
        {
            /// <summary>
            /// Indicates that certain arguments were not provided.
            /// </summary>
            public const string Missing = "arg.missing";

            /// <summary>
            /// Indicates that a provided argument doesn't contain a type that the function expected.
            /// </summary>
            public const string TypeMismatch = "arg.bad_type";

            /// <summary>
            /// Indicates that an argument wasn't valid for the function.
            /// </summary>
            public const string Invalid = "arg.bad";
        }
    }
}
