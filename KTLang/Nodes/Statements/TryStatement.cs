using KTLang.Tokenizer;
using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Nodes.Statements
{
    /// <summary>
    /// Attempts to run the body unless an error is thrown.
    /// </summary>
    public sealed class TryStatement(Statement tryBranch, Statement catchBranch, Token? catchVariable = null, Statement? finallyBranch = null) : Statement
    {
        /// <summary>
        /// The statement that should be executed.
        /// </summary>
        public Statement TryBranch { get; } = tryBranch;

        /// <summary>
        /// The statement that should be executed if something goes wrong.
        /// </summary>
        public Statement CatchBranch { get; } = catchBranch;

        /// <summary>
        /// The variable that gets defined with the exception object.
        /// </summary>
        public Token? CatchVariable { get; } = catchVariable;

        /// <summary>
        /// The statement that should be executed regardless if something went wrong.
        /// </summary>
        public Statement? FinallyBranch { get; } = finallyBranch;
    }
}
