using KTLang.Nodes.Expressions;
using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Nodes.Statements
{
    /// <summary>
    /// A statement that throws a user error.
    /// </summary>
    public sealed class ThrowStatement(Expression message) : Statement
    {
        /// <summary>
        /// The expression that evaluates to the message.
        /// </summary>
        public Expression Message { get; } = message;
    }
}
