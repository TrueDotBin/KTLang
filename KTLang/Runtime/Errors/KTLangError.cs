using KTLang.Runtime.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Runtime.Errors
{
    /// <summary>
    /// A runtime error that KTLang or a function can throw.
    /// </summary>
    public sealed class KTLangError(string code, string? message = null) : KTLangType
    {
        /// <summary>
        /// An identifier for the kind of error.
        /// </summary>
        public string Code { get; } = code;

        /// <summary>
        /// A message telling the user what went wrong.
        /// </summary>
        public string? Message { get; } = message;

        /// <inheritdoc/>
        public override KTLangType? GetMember(string member) => member switch
        {
            "code" => new KTLangString(Code),
            "message" => new KTLangString(Message ?? Code),
            _ => base.GetMember(member)
        };
    }
}
