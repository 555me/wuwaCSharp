namespace Google.FlatBuffers;

public class Options
{
	public const int DEFAULT_MAX_DEPTH = 64;

	public const int DEFAULT_MAX_TABLES = 1000000;

	private int max_depth;

	private int max_tables;

	private bool string_end_check;

	private bool alignment_check;

	public int maxDepth
	{
		get
		{
			return max_depth;
		}
		set
		{
			max_depth = value;
		}
	}

	public int maxTables
	{
		get
		{
			return max_tables;
		}
		set
		{
			max_tables = value;
		}
	}

	public bool stringEndCheck
	{
		get
		{
			return string_end_check;
		}
		set
		{
			string_end_check = value;
		}
	}

	public bool alignmentCheck
	{
		get
		{
			return alignment_check;
		}
		set
		{
			alignment_check = value;
		}
	}

	public Options()
	{
		max_depth = 64;
		max_tables = 1000000;
		string_end_check = true;
		alignment_check = true;
	}

	public Options(int maxDepth, int maxTables, bool stringEndCheck, bool alignmentCheck)
	{
		max_depth = maxDepth;
		max_tables = maxTables;
		string_end_check = stringEndCheck;
		alignment_check = alignmentCheck;
	}
}
