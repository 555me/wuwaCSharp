using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SCreatureGenNavAssistFileExportDefine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int AreasLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SCreatureGenNavAssistFileExportDefine GetRootAsSCreatureGenNavAssistFileExportDefine(ByteBuffer _bb)
	{
		return GetRootAsSCreatureGenNavAssistFileExportDefine(_bb, default);
	}

	public static SCreatureGenNavAssistFileExportDefine GetRootAsSCreatureGenNavAssistFileExportDefine(ByteBuffer _bb, SCreatureGenNavAssistFileExportDefine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SCreatureGenNavAssistFileExportDefine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public SCreatureGenNavAssistAreaExportDefine? Areas(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(SCreatureGenNavAssistAreaExportDefine).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public SCreatureGenNavAssistAreaExportDefine[] Areas()
	{
		return AreasIter().ToArray();
	}

	public IEnumerable<SCreatureGenNavAssistAreaExportDefine> AreasIter()
	{
		int length = AreasLength;
		for (int i = 0; i < length; i++)
		{
			SCreatureGenNavAssistAreaExportDefine? sCreatureGenNavAssistAreaExportDefine = Areas(i);
			if (sCreatureGenNavAssistAreaExportDefine.HasValue)
			{
				yield return sCreatureGenNavAssistAreaExportDefine.Value;
			}
		}
	}
}
