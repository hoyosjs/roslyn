using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Test.Utilities;
using Roslyn.Test.Utilities;
using Roslyn.Utilities;

var source =
@"
class Test
{ 
	static void Main()
	{
		var f = new float?[4096];
		for (int i = 0; i < 4096 ; i++)
		{
			f[i] = 4096 - i;
		}

		System.Console.WriteLine(Calculate(f));
	}

	public static double? Calculate(float?[] f)
	{
		" + $"        return {BuildSequenceOfBinaryExpressions_01()};" + @"
	}
}
";

Stopwatch stopWatch = Stopwatch.StartNew();
var compilation = CodeGenOperators.CreateCompilation(source, options: TestOptions.ReleaseExe);

// (17,16): error CS8078: An expression is too long or complex to compile
//         return 1 * f[0] + 2 * f[1] + 3 * f[2] + 4 * f[3] + ...
var diagnostic = TestHelpers.Diagnostic(Microsoft.CodeAnalysis.CSharp.ErrorCode.ERR_InsufficientStack, "1", null, null, null, false, false).WithLocation(17, 18);

compilation.VerifyEmitDiagnostics(diagnostic);
TimeSpan ts = stopWatch.Elapsed;
Console.WriteLine($"{ts.Hours:00}:{ts.Minutes:00}:{ts.Seconds:00}.{ts.Milliseconds/10:00}");

static string BuildSequenceOfBinaryExpressions_01(int count = 4096)
{
	var builder = new System.Text.StringBuilder();
	int i;
	for (i = 0; i < count; i++)
	{
		builder.Append(i + 1);
		builder.Append(" * ");
		builder.Append("f[");
		builder.Append(i);
		builder.Append("] + ");
	}

	builder.Append(i + 1);

	return builder.ToString();
}

public class CodeGenOperators : CSharpTestBase {}

