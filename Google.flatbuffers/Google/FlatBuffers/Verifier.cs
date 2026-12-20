using System;

namespace Google.FlatBuffers;

public class Verifier
{
	private ByteBuffer verifier_buffer;

	private Options verifier_options;

	private int depth_cnt;

	private int num_tables_cnt;

	public const int SIZE_BYTE = 1;

	public const int SIZE_INT = 4;

	public const int SIZE_U_OFFSET = 4;

	public const int SIZE_S_OFFSET = 4;

	public const int SIZE_V_OFFSET = 2;

	public const int SIZE_PREFIX_LENGTH = 4;

	public const int FLATBUFFERS_MAX_BUFFER_SIZE = int.MaxValue;

	public const int FILE_IDENTIFIER_LENGTH = 4;

	public ByteBuffer Buf
	{
		get
		{
			return verifier_buffer;
		}
		set
		{
			verifier_buffer = value;
		}
	}

	public Options options
	{
		get
		{
			return verifier_options;
		}
		set
		{
			verifier_options = value;
		}
	}

	public int depth
	{
		get
		{
			return depth_cnt;
		}
		set
		{
			depth_cnt = value;
		}
	}

	public int numTables
	{
		get
		{
			return num_tables_cnt;
		}
		set
		{
			num_tables_cnt = value;
		}
	}

	public Verifier()
	{
		verifier_buffer = null;
		verifier_options = null;
		depth_cnt = 0;
		num_tables_cnt = 0;
	}

	public Verifier(ByteBuffer buf, Options options = null)
	{
		verifier_buffer = buf;
		verifier_options = options ?? new Options();
		depth_cnt = 0;
		num_tables_cnt = 0;
	}

	public Verifier SetMaxDepth(int value)
	{
		verifier_options.maxDepth = value;
		return this;
	}

	public Verifier SetMaxTables(int value)
	{
		verifier_options.maxTables = value;
		return this;
	}

	public Verifier SetAlignmentCheck(bool value)
	{
		verifier_options.alignmentCheck = value;
		return this;
	}

	public Verifier SetStringCheck(bool value)
	{
		verifier_options.stringEndCheck = value;
		return this;
	}

	private bool BufferHasIdentifier(ByteBuffer buf, uint startPos, string identifier)
	{
		if (identifier.Length != 4)
		{
			throw new ArgumentException("FlatBuffers: file identifier must be length" + Convert.ToString(4));
		}
		for (int i = 0; i < 4; i++)
		{
			if ((sbyte)identifier[i] != verifier_buffer.GetSbyte(Convert.ToInt32(4 + i + startPos)))
			{
				return false;
			}
		}
		return true;
	}

	private uint ReadUOffsetT(ByteBuffer buf, uint pos)
	{
		return buf.GetUint(Convert.ToInt32(pos));
	}

	private int ReadSOffsetT(ByteBuffer buf, int pos)
	{
		return buf.GetInt(pos);
	}

	private short ReadVOffsetT(ByteBuffer buf, int pos)
	{
		return buf.GetShort(pos);
	}

	private short GetVRelOffset(int pos, short vtableOffset)
	{
		short result = 0;
		try
		{
			short num = Convert.ToInt16(pos - ReadSOffsetT(verifier_buffer, pos));
			result = (short)((vtableOffset < ReadVOffsetT(verifier_buffer, num)) ? ReadVOffsetT(verifier_buffer, num + vtableOffset) : 0);
		}
		catch (Exception arg)
		{
			Console.WriteLine("Exception: {0}", arg);
			return result;
		}
		return result;
	}

	private uint GetVOffset(uint tablePos, short vtableOffset)
	{
		uint num = 0u;
		short vRelOffset = GetVRelOffset(Convert.ToInt32(tablePos), vtableOffset);
		if (vRelOffset != 0)
		{
			return Convert.ToUInt32(tablePos + vRelOffset);
		}
		return 0u;
	}

	private bool CheckComplexity()
	{
		if (depth <= options.maxDepth)
		{
			return numTables <= options.maxTables;
		}
		return false;
	}

	private bool CheckAlignment(uint element, ulong align)
	{
		if ((element & (align - 1)) != 0L)
		{
			return !options.alignmentCheck;
		}
		return true;
	}

	private bool CheckElement(uint pos, ulong elementSize)
	{
		if (elementSize < Convert.ToUInt64(verifier_buffer.Length))
		{
			return pos <= Convert.ToUInt32(verifier_buffer.Length) - elementSize;
		}
		return false;
	}

	private bool CheckScalar(uint pos, ulong elementSize)
	{
		if (CheckAlignment(pos, elementSize))
		{
			return CheckElement(pos, elementSize);
		}
		return false;
	}

	private bool CheckOffset(uint offset)
	{
		return CheckScalar(offset, 4uL);
	}

	private checkElementStruct CheckVectorOrString(uint pos, ulong elementSize)
	{
		checkElementStruct result = new checkElementStruct
		{
			elementValid = false,
			elementOffset = 0u
		};
		if (!CheckScalar(pos, 4uL))
		{
			return result;
		}
		uint num = ReadUOffsetT(verifier_buffer, pos);
		ulong num2 = int.MaxValue / elementSize;
		if (num >= num2)
		{
			return result;
		}
		uint num3 = 4 + Convert.ToUInt32(elementSize) * num;
		uint elementOffset = pos + num3;
		result.elementValid = CheckElement(pos, num3);
		result.elementOffset = elementOffset;
		return result;
	}

	private bool CheckString(uint pos)
	{
		checkElementStruct checkElementStruct2 = CheckVectorOrString(pos, 1uL);
		if (options.stringEndCheck)
		{
			checkElementStruct2.elementValid = checkElementStruct2.elementValid && CheckScalar(checkElementStruct2.elementOffset, 1uL);
			checkElementStruct2.elementValid = checkElementStruct2.elementValid && verifier_buffer.GetSbyte(Convert.ToInt32(checkElementStruct2.elementOffset)) == 0;
		}
		return checkElementStruct2.elementValid;
	}

	private bool CheckVector(uint pos, ulong elementSize)
	{
		return CheckVectorOrString(pos, elementSize).elementValid;
	}

	private bool CheckTable(uint tablePos, VerifyTableAction verifyAction)
	{
		return verifyAction(this, tablePos);
	}

	private bool CheckStringFunc(Verifier verifier, uint pos)
	{
		return verifier.CheckString(pos);
	}

	private bool CheckVectorOfObjects(uint pos, VerifyTableAction verifyAction)
	{
		if (!CheckVector(pos, 4uL))
		{
			return false;
		}
		uint num = ReadUOffsetT(verifier_buffer, pos);
		uint num2 = pos + 4;
		uint num3 = 0u;
		for (uint num4 = 0u; num4 < num; num4++)
		{
			num3 = num2 + num4 * 4;
			if (!CheckIndirectOffset(num3))
			{
				return false;
			}
			uint indirectOffset = GetIndirectOffset(num3);
			if (!verifyAction(this, indirectOffset))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckIndirectOffset(uint pos)
	{
		if (!CheckScalar(pos, 4uL))
		{
			return false;
		}
		uint num = ReadUOffsetT(verifier_buffer, pos);
		if (num == 0 || num >= int.MaxValue)
		{
			return false;
		}
		return CheckElement(pos + num, 1uL);
	}

	private bool CheckBufferFromStart(string identifier, uint startPos, VerifyTableAction verifyAction)
	{
		if (identifier != null && identifier.Length == 0 && (verifier_buffer.Length < 8 || !BufferHasIdentifier(verifier_buffer, startPos, identifier)))
		{
			return false;
		}
		if (!CheckIndirectOffset(startPos))
		{
			return false;
		}
		uint indirectOffset = GetIndirectOffset(startPos);
		return CheckTable(indirectOffset, verifyAction);
	}

	private uint GetIndirectOffset(uint pos)
	{
		return pos + ReadUOffsetT(verifier_buffer, pos);
	}

	public bool VerifyTableStart(uint tablePos)
	{
		depth_cnt++;
		num_tables_cnt++;
		if (!CheckScalar(tablePos, 4uL))
		{
			return false;
		}
		uint num = (uint)(tablePos - ReadSOffsetT(verifier_buffer, Convert.ToInt32(tablePos)));
		if (CheckComplexity() && CheckScalar(num, 2uL) && CheckAlignment(Convert.ToUInt32(ReadVOffsetT(verifier_buffer, Convert.ToInt32(num))), 2uL))
		{
			return CheckElement(num, Convert.ToUInt64(ReadVOffsetT(verifier_buffer, Convert.ToInt32(num))));
		}
		return false;
	}

	public bool VerifyTableEnd(uint tablePos)
	{
		depth--;
		return true;
	}

	public bool VerifyField(uint tablePos, short offsetId, ulong elementSize, ulong align, bool required)
	{
		uint vOffset = GetVOffset(tablePos, offsetId);
		if (vOffset != 0)
		{
			if (CheckAlignment(vOffset, align))
			{
				return CheckElement(vOffset, elementSize);
			}
			return false;
		}
		return !required;
	}

	public bool VerifyString(uint tablePos, short vOffset, bool required)
	{
		uint vOffset2 = GetVOffset(tablePos, vOffset);
		if (vOffset2 == 0)
		{
			return !required;
		}
		if (!CheckIndirectOffset(vOffset2))
		{
			return false;
		}
		uint indirectOffset = GetIndirectOffset(vOffset2);
		return CheckString(indirectOffset);
	}

	public bool VerifyVectorOfData(uint tablePos, short vOffset, ulong elementSize, bool required)
	{
		uint vOffset2 = GetVOffset(tablePos, vOffset);
		if (vOffset2 == 0)
		{
			return !required;
		}
		if (!CheckIndirectOffset(vOffset2))
		{
			return false;
		}
		uint indirectOffset = GetIndirectOffset(vOffset2);
		return CheckVector(indirectOffset, elementSize);
	}

	public bool VerifyVectorOfStrings(uint tablePos, short offsetId, bool required)
	{
		uint vOffset = GetVOffset(tablePos, offsetId);
		if (vOffset == 0)
		{
			return !required;
		}
		if (!CheckIndirectOffset(vOffset))
		{
			return false;
		}
		uint indirectOffset = GetIndirectOffset(vOffset);
		return CheckVectorOfObjects(indirectOffset, CheckStringFunc);
	}

	public bool VerifyVectorOfTables(uint tablePos, short offsetId, VerifyTableAction verifyAction, bool required)
	{
		uint vOffset = GetVOffset(tablePos, offsetId);
		if (vOffset == 0)
		{
			return !required;
		}
		if (!CheckIndirectOffset(vOffset))
		{
			return false;
		}
		uint indirectOffset = GetIndirectOffset(vOffset);
		return CheckVectorOfObjects(indirectOffset, verifyAction);
	}

	public bool VerifyTable(uint tablePos, short offsetId, VerifyTableAction verifyAction, bool required)
	{
		uint vOffset = GetVOffset(tablePos, offsetId);
		if (vOffset == 0)
		{
			return !required;
		}
		if (!CheckIndirectOffset(vOffset))
		{
			return false;
		}
		uint indirectOffset = GetIndirectOffset(vOffset);
		return CheckTable(indirectOffset, verifyAction);
	}

	public bool VerifyNestedBuffer(uint tablePos, short offsetId, VerifyTableAction verifyAction, bool required)
	{
		uint vOffset = GetVOffset(tablePos, offsetId);
		if (vOffset == 0)
		{
			return !required;
		}
		uint indirectOffset = GetIndirectOffset(vOffset);
		if (!CheckVector(indirectOffset, 1uL))
		{
			return false;
		}
		if (verifyAction != null)
		{
			uint value = ReadUOffsetT(verifier_buffer, indirectOffset);
			uint value2 = indirectOffset + 4;
			if (!new Verifier(new ByteBuffer(verifier_buffer.ToArray(Convert.ToInt32(value2), Convert.ToInt32(value))), options).CheckBufferFromStart("", 0u, verifyAction))
			{
				return false;
			}
		}
		return true;
	}

	public bool VerifyUnionData(uint pos, ulong elementSize, ulong align)
	{
		if (CheckAlignment(pos, align))
		{
			return CheckElement(pos, elementSize);
		}
		return false;
	}

	public bool VerifyUnionString(uint pos)
	{
		return CheckString(pos);
	}

	public bool VerifyUnion(uint tablePos, short typeIdVOffset, short valueVOffset, VerifyUnionAction verifyAction, bool required)
	{
		uint vOffset = GetVOffset(tablePos, typeIdVOffset);
		if (vOffset == 0)
		{
			return !required;
		}
		if (!CheckAlignment(vOffset, 1uL) || !CheckElement(vOffset, 1uL))
		{
			return false;
		}
		byte typeId = verifier_buffer.Get(Convert.ToInt32(vOffset));
		vOffset = GetVOffset(tablePos, valueVOffset);
		if (vOffset == 0)
		{
			return verifyAction(this, typeId, Convert.ToUInt32(verifier_buffer.Length));
		}
		if (!CheckIndirectOffset(vOffset))
		{
			return false;
		}
		uint indirectOffset = GetIndirectOffset(vOffset);
		return verifyAction(this, typeId, indirectOffset);
	}

	public bool VerifyVectorOfUnion(uint tablePos, short typeOffsetId, short offsetId, VerifyUnionAction verifyAction, bool required)
	{
		uint vOffset = GetVOffset(tablePos, typeOffsetId);
		if (vOffset == 0)
		{
			return !required;
		}
		if (!CheckIndirectOffset(vOffset))
		{
			return false;
		}
		uint indirectOffset = GetIndirectOffset(vOffset);
		vOffset = GetVOffset(tablePos, offsetId);
		if (!CheckIndirectOffset(vOffset))
		{
			return false;
		}
		uint indirectOffset2 = GetIndirectOffset(vOffset);
		if (!CheckVector(indirectOffset, 1uL) || !CheckVector(indirectOffset2, 4uL))
		{
			return false;
		}
		uint num = ReadUOffsetT(verifier_buffer, indirectOffset);
		uint num2 = ReadUOffsetT(verifier_buffer, indirectOffset2);
		if (num != num2)
		{
			return false;
		}
		uint num3 = indirectOffset + 4;
		uint num4 = indirectOffset2 + 4;
		for (uint num5 = 0u; num5 < num; num5++)
		{
			byte typeId = verifier_buffer.Get(Convert.ToInt32(num3 + num5 * 4));
			uint pos = num4 + num5 * 4;
			if (!CheckIndirectOffset(pos))
			{
				return false;
			}
			uint indirectOffset3 = GetIndirectOffset(pos);
			if (!verifyAction(this, typeId, indirectOffset3))
			{
				return false;
			}
		}
		return true;
	}

	public bool VerifyBuffer(string identifier, bool sizePrefixed, VerifyTableAction verifyAction)
	{
		depth = 0;
		numTables = 0;
		uint num = (uint)verifier_buffer.Position;
		if (sizePrefixed)
		{
			num = (uint)(verifier_buffer.Position + 4);
			if (!CheckScalar((uint)verifier_buffer.Position, 4uL))
			{
				return false;
			}
			if (ReadUOffsetT(verifier_buffer, (uint)verifier_buffer.Position) != (uint)(verifier_buffer.Length - (int)num))
			{
				return false;
			}
		}
		return CheckBufferFromStart(identifier, num, verifyAction);
	}
}
