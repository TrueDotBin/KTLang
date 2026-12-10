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
        /// <inheritdoc/>
        public override string TypeName { get; } = "error";

        /// <summary>
        /// An identifier for the kind of error.
        /// </summary>
        public string Code { get; } = code;

        /// <summary>
        /// A message telling the user what went wrong.
        /// </summary>
        public string? Message { get; } = message;

        /// <summary>
        /// Structured data specific to the error kind.
        /// </summary>
        public Dictionary<string, KTLangType> Fields { get; set; } = [];

        /// <inheritdoc/>
        public override KTLangType? GetMember(string member)
        {
            switch (member)
            {
                case "code":
                    return new KTLangString(Code);

                case "message":
                    return new KTLangString(Message ?? Code);

                default:
                    if (!Fields.TryGetValue(member, out var field))
                        return base.GetMember(member);

                    return field;
            }
        }
    }
}
