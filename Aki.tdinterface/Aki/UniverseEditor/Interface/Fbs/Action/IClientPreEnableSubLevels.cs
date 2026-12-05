using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientPreEnableSubLevels : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EnableLevelsLength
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

	public int DisableLevelsLength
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

	public IEnableSubLevelTransitionWithSceneCapture? TransitionOption
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IEnableSubLevelTransitionWithSceneCapture).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsWaitForEnableComplete
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientPreEnableSubLevels GetRootAsIClientPreEnableSubLevels(ByteBuffer _bb)
	{
		return GetRootAsIClientPreEnableSubLevels(_bb, default);
	}

	public static IClientPreEnableSubLevels GetRootAsIClientPreEnableSubLevels(ByteBuffer _bb, IClientPreEnableSubLevels obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientPreEnableSubLevels __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string EnableLevels(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string DisableLevels(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IClientPreEnableSubLevels> CreateIClientPreEnableSubLevels(FlatBufferBuilder builder, VectorOffset EnableLevelsOffset = default(VectorOffset), VectorOffset DisableLevelsOffset = default(VectorOffset), Offset<IEnableSubLevelTransitionWithSceneCapture> TransitionOptionOffset = default(Offset<IEnableSubLevelTransitionWithSceneCapture>), bool IsWaitForEnableComplete = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTransitionOption(builder, TransitionOptionOffset);
		AddDisableLevels(builder, DisableLevelsOffset);
		AddEnableLevels(builder, EnableLevelsOffset);
		AddNullMask(builder, NullMask);
		AddIsWaitForEnableComplete(builder, IsWaitForEnableComplete);
		return EndIClientPreEnableSubLevels(builder);
	}

	public static void StartIClientPreEnableSubLevels(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEnableLevels(FlatBufferBuilder builder, VectorOffset enableLevelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, enableLevelsOffset.Value, 0);
	}

	public static VectorOffset CreateEnableLevelsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableLevelsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnableLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDisableLevels(FlatBufferBuilder builder, VectorOffset disableLevelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, disableLevelsOffset.Value, 0);
	}

	public static VectorOffset CreateDisableLevelsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableLevelsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDisableLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTransitionOption(FlatBufferBuilder builder, Offset<IEnableSubLevelTransitionWithSceneCapture> transitionOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, transitionOptionOffset.Value, 0);
	}

	public static void AddIsWaitForEnableComplete(FlatBufferBuilder builder, bool isWaitForEnableComplete)
	{
		builder.AddBool(3, isWaitForEnableComplete, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IClientPreEnableSubLevels> EndIClientPreEnableSubLevels(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientPreEnableSubLevels>(builder.EndTable());
	}

	public IClientPreEnableSubLevelsT UnPack()
	{
		IClientPreEnableSubLevelsT clientPreEnableSubLevelsT = new IClientPreEnableSubLevelsT();
		UnPackTo(clientPreEnableSubLevelsT);
		return clientPreEnableSubLevelsT;
	}

	public void UnPackTo(IClientPreEnableSubLevelsT _o)
	{
		_o.EnableLevels = new List<string>();
		for (int i = 0; i < EnableLevelsLength; i++)
		{
			_o.EnableLevels.Add(EnableLevels(i));
		}
		_o.DisableLevels = new List<string>();
		for (int j = 0; j < DisableLevelsLength; j++)
		{
			_o.DisableLevels.Add(DisableLevels(j));
		}
		_o.TransitionOption = (TransitionOption.HasValue ? TransitionOption.Value.UnPack() : null);
		_o.IsWaitForEnableComplete = IsWaitForEnableComplete;
		_o.NullMask = NullMask;
	}

	public static Offset<IClientPreEnableSubLevels> Pack(FlatBufferBuilder builder, IClientPreEnableSubLevelsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset enableLevelsOffset = default;
		if (_o.EnableLevels != null)
		{
			StringOffset[] array = new StringOffset[_o.EnableLevels.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.EnableLevels[i]);
			}
			enableLevelsOffset = CreateEnableLevelsVector(builder, array);
		}
		VectorOffset disableLevelsOffset = default;
		if (_o.DisableLevels != null)
		{
			StringOffset[] array2 = new StringOffset[_o.DisableLevels.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.DisableLevels[j]);
			}
			disableLevelsOffset = CreateDisableLevelsVector(builder, array2);
		}
		Offset<IEnableSubLevelTransitionWithSceneCapture> transitionOptionOffset = ((_o.TransitionOption == null) ? default(Offset<IEnableSubLevelTransitionWithSceneCapture>) : IEnableSubLevelTransitionWithSceneCapture.Pack(builder, _o.TransitionOption));
		return CreateIClientPreEnableSubLevels(builder, enableLevelsOffset, disableLevelsOffset, transitionOptionOffset, _o.IsWaitForEnableComplete, _o.NullMask);
	}
}
