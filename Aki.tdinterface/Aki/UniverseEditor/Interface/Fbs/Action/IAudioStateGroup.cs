using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAudioStateGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Group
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

	public int StatesLength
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

	public static IAudioStateGroup GetRootAsIAudioStateGroup(ByteBuffer _bb)
	{
		return GetRootAsIAudioStateGroup(_bb, default);
	}

	public static IAudioStateGroup GetRootAsIAudioStateGroup(ByteBuffer _bb, IAudioStateGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAudioStateGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGroupBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetGroupArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public string States(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IAudioStateGroup> CreateIAudioStateGroup(FlatBufferBuilder builder, StringOffset GroupOffset = default(StringOffset), VectorOffset StatesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStates(builder, StatesOffset);
		AddGroup(builder, GroupOffset);
		return EndIAudioStateGroup(builder);
	}

	public static void StartIAudioStateGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGroup(FlatBufferBuilder builder, StringOffset groupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, groupOffset.Value, 0);
	}

	public static void AddStates(FlatBufferBuilder builder, VectorOffset statesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, statesOffset.Value, 0);
	}

	public static VectorOffset CreateStatesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IAudioStateGroup> EndIAudioStateGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAudioStateGroup>(builder.EndTable());
	}

	public IAudioStateGroupT UnPack()
	{
		IAudioStateGroupT audioStateGroupT = new IAudioStateGroupT();
		UnPackTo(audioStateGroupT);
		return audioStateGroupT;
	}

	public void UnPackTo(IAudioStateGroupT _o)
	{
		_o.Group = Group;
		_o.States = new List<string>();
		for (int i = 0; i < StatesLength; i++)
		{
			_o.States.Add(States(i));
		}
	}

	public static Offset<IAudioStateGroup> Pack(FlatBufferBuilder builder, IAudioStateGroupT _o)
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
		StringOffset groupOffset = ((_o.Group == null) ? default(StringOffset) : builder.CreateString(_o.Group));
		VectorOffset statesOffset = default;
		if (_o.States != null)
		{
			StringOffset[] array = new StringOffset[_o.States.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.States[i]);
			}
			statesOffset = CreateStatesVector(builder, array);
		}
		return CreateIAudioStateGroup(builder, groupOffset, statesOffset);
	}
}
