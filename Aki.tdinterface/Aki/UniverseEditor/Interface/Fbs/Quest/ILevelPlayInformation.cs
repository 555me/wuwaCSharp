using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILevelPlayInformation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidMainTitle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SubTitlesLength
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ILevelPlayInformation GetRootAsILevelPlayInformation(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayInformation(_bb, default);
	}

	public static ILevelPlayInformation GetRootAsILevelPlayInformation(ByteBuffer _bb, ILevelPlayInformation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayInformation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidMainTitleBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidMainTitleArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IInformationSubTitle? SubTitles(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IInformationSubTitle).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelPlayInformation> CreateILevelPlayInformation(FlatBufferBuilder builder, StringOffset TidMainTitleOffset = default(StringOffset), VectorOffset SubTitlesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSubTitles(builder, SubTitlesOffset);
		AddTidMainTitle(builder, TidMainTitleOffset);
		return EndILevelPlayInformation(builder);
	}

	public static void StartILevelPlayInformation(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTidMainTitle(FlatBufferBuilder builder, StringOffset tidMainTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidMainTitleOffset.Value, 0);
	}

	public static void AddSubTitles(FlatBufferBuilder builder, VectorOffset subTitlesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, subTitlesOffset.Value, 0);
	}

	public static VectorOffset CreateSubTitlesVector(FlatBufferBuilder builder, Offset<IInformationSubTitle>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTitlesVectorBlock(FlatBufferBuilder builder, Offset<IInformationSubTitle>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInformationSubTitle>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTitlesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInformationSubTitle>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInformationSubTitle>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTitlesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInformationSubTitle>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSubTitlesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelPlayInformation> EndILevelPlayInformation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayInformation>(builder.EndTable());
	}

	public ILevelPlayInformationT UnPack()
	{
		ILevelPlayInformationT levelPlayInformationT = new ILevelPlayInformationT();
		UnPackTo(levelPlayInformationT);
		return levelPlayInformationT;
	}

	public void UnPackTo(ILevelPlayInformationT _o)
	{
		_o.TidMainTitle = TidMainTitle;
		_o.SubTitles = new List<IInformationSubTitleT>();
		for (int i = 0; i < SubTitlesLength; i++)
		{
			_o.SubTitles.Add(SubTitles(i).HasValue ? SubTitles(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelPlayInformation> Pack(FlatBufferBuilder builder, ILevelPlayInformationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidMainTitleOffset = ((_o.TidMainTitle == null) ? default(StringOffset) : builder.CreateString(_o.TidMainTitle));
		VectorOffset subTitlesOffset = default;
		if (_o.SubTitles != null)
		{
			Offset<IInformationSubTitle>[] array = new Offset<IInformationSubTitle>[_o.SubTitles.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IInformationSubTitle.Pack(builder, _o.SubTitles[i]);
			}
			subTitlesOffset = CreateSubTitlesVector(builder, array);
		}
		return CreateILevelPlayInformation(builder, tidMainTitleOffset, subTitlesOffset);
	}
}
