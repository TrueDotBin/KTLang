using KTLang.Exceptions;
using KTLang.Parsing;
using KTLang.Runtime;
using KTLang.Tokenizer;
using System;
using System.Collections.Generic;
using System.Text;

namespace KTLang.Cli
{
    /// <summary>
    /// Runs a KTLang script, or starts a KTLang REPL.
    /// </summary>
    public static class Runner
    {
        private static readonly Interpreter _globalInterpreter = new(new DefaultHost());

        private static void RunLine(string line, Interpreter interpreter)
        {
            var tokens = new Lexer(line).Tokenize();
            var statements = new Parser(tokens).Parse();

            interpreter.Interpret(statements);
        }

        static Runner()
        {
            _globalInterpreter.RegisterDefaultModules();
        }

        /// <summary>
        /// Runs a KTLang script.
        /// </summary>
        /// <param name="path">The path of the script.</param>
        public static void RunScript(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Cannot open non-existent script file: {path}");

            var source = File.ReadAllText(path);

            var tokens = new Lexer(source).Tokenize();
            var statements = new Parser(tokens).Parse();

            _globalInterpreter.Interpret(statements);
        }

        /// <summary>
        /// Starts the KTLang REPL.
        /// </summary>
        public static void StartRepl()
        {
            Console.WriteLine($"KTLang version {KTLangVersionInfo.VersionString}");
            Console.WriteLine($"Type 'exit' to quit");
            Console.WriteLine();

            var interpreter = new Interpreter(new DefaultHost());
            interpreter.RegisterDefaultModules();

            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input == "exit")
                    break;

                try
                {
                    RunLine(input, interpreter);
                }
                catch (KTLangThrownException kex)
                {
                    Console.Error.WriteLine(kex.Message);

                    if (kex.Error.Fields.Count > 0)
                    {
                        Console.Error.WriteLine();
                        Console.Error.WriteLine($"Fields:");

                        foreach (var field in kex.Error.Fields)
                        {
                            Console.Error.WriteLine($"\t{field.Key}: {field.Value}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(ex.Message);
                }
            }
        }
    }
}
