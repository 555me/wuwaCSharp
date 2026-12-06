using System.Globalization;
using System.Threading;

namespace System.Text.RegularExpressions.Symbolic;

internal static class UnicodeCategoryConditions
{
	private static readonly BDD[] s_categories = new BDD[30];

	private static volatile BDD s_whiteSpace;

	private static volatile BDD s_wordLetter;

	private static volatile BDD s_wordLetterForAnchors;

	public static BDD WhiteSpace => s_whiteSpace ?? Interlocked.CompareExchange(ref s_whiteSpace, BDD.Deserialize(UnicodeCategoryRanges.SerializedWhitespaceBDD), null) ?? s_whiteSpace;

	public static BDD GetCategory(UnicodeCategory category)
	{
		return s_categories[(int)category] ?? Interlocked.CompareExchange(ref s_categories[(int)category], BDD.Deserialize(UnicodeCategoryRanges.GetSerializedCategory(category)), null) ?? s_categories[(int)category];
	}

	public static BDD WordLetter(CharSetSolver solver)
	{
		BDD bDD = s_wordLetter;
		if (bDD == null)
		{
			_003C_003Ey__InlineArray8<BDD> buffer = default;
			buffer[0] = GetCategory(UnicodeCategory.UppercaseLetter);
			buffer[1] = GetCategory(UnicodeCategory.LowercaseLetter);
			buffer[2] = GetCategory(UnicodeCategory.TitlecaseLetter);
			buffer[3] = GetCategory(UnicodeCategory.ModifierLetter);
			buffer[4] = GetCategory(UnicodeCategory.OtherLetter);
			buffer[5] = GetCategory(UnicodeCategory.NonSpacingMark);
			buffer[6] = GetCategory(UnicodeCategory.DecimalDigitNumber);
			buffer[7] = GetCategory(UnicodeCategory.ConnectorPunctuation);
			bDD = Interlocked.CompareExchange(ref s_wordLetter, solver.Or(buffer), null) ?? s_wordLetter;
		}
		return bDD;
	}

	public static BDD WordLetterForAnchors(CharSetSolver solver)
	{
		return s_wordLetterForAnchors ?? Interlocked.CompareExchange(ref s_wordLetterForAnchors, solver.Or(WordLetter(solver), solver.CreateBDDFromRange('\u200c', '\u200d')), null) ?? s_wordLetterForAnchors;
	}
}
