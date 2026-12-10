using KTLang.Runtime.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Exceptions
{
    /// <summary>
    /// An exception that wraps the <see cref="KTLangError"/> type. This class cannot be inherited from.
    /// </summary>
    public sealed class KTLangThrownException(KTLangError error)
        : Exception($"{error.Code}" + (string.IsNullOrEmpty(error.Message) ? "" : $": {error.Message}"))
    {
        /// <summary>
        /// The error type that this exception wraps.
        /// </summary>
        public KTLangError Error { get; } = error;
    }
}
