using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNpcSequencePerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return (ENpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Sequence
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int PlaySettingsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public INpcGroupSequenceStaticEntityBinding? Binding
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(INpcGroupSequenceStaticEntityBinding).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BlendOutAnimLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ISetNpcSequencePerform GetRootAsISetNpcSequencePerform(ByteBuffer _bb)
	{
		return GetRootAsISetNpcSequencePerform(_bb, default);
	}

	public static ISetNpcSequencePerform GetRootAsISetNpcSequencePerform(ByteBuffer _bb, ISetNpcSequencePerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNpcSequencePerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSequenceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSequenceArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public INpcGroupSequencePlaySetting? PlaySettings(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(INpcGroupSequencePlaySetting).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public INpcGroupSequenceBlendAnim? BlendOutAnim(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(INpcGroupSequenceBlendAnim).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISetNpcSequencePerform> CreateISetNpcSequencePerform(FlatBufferBuilder builder, ENpcGroupPerformType Type = ENpcGroupPerformType.HandInHand, StringOffset SequenceOffset = default(StringOffset), VectorOffset PlaySettingsOffset = default(VectorOffset), Offset<INpcGroupSequenceStaticEntityBinding> BindingOffset = default(Offset<INpcGroupSequenceStaticEntityBinding>), VectorOffset BlendOutAnimOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddBlendOutAnim(builder, BlendOutAnimOffset);
		AddBinding(builder, BindingOffset);
		AddPlaySettings(builder, PlaySettingsOffset);
		AddSequence(builder, SequenceOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndISetNpcSequencePerform(builder);
	}

	public static void StartISetNpcSequencePerform(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupPerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSequence(FlatBufferBuilder builder, StringOffset sequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sequenceOffset.Value, 0);
	}

	public static void AddPlaySettings(FlatBufferBuilder builder, VectorOffset playSettingsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, playSettingsOffset.Value, 0);
	}

	public static VectorOffset CreatePlaySettingsVector(FlatBufferBuilder builder, Offset<INpcGroupSequencePlaySetting>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaySettingsVectorBlock(FlatBufferBuilder builder, Offset<INpcGroupSequencePlaySetting>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INpcGroupSequencePlaySetting>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaySettingsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INpcGroupSequencePlaySetting>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INpcGroupSequencePlaySetting>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaySettingsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INpcGroupSequencePlaySetting>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPlaySettingsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBinding(FlatBufferBuilder builder, Offset<INpcGroupSequenceStaticEntityBinding> bindingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, bindingOffset.Value, 0);
	}

	public static void AddBlendOutAnim(FlatBufferBuilder builder, VectorOffset blendOutAnimOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, blendOutAnimOffset.Value, 0);
	}

	public static VectorOffset CreateBlendOutAnimVector(FlatBufferBuilder builder, Offset<INpcGroupSequenceBlendAnim>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBlendOutAnimVectorBlock(FlatBufferBuilder builder, Offset<INpcGroupSequenceBlendAnim>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INpcGroupSequenceBlendAnim>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBlendOutAnimVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INpcGroupSequenceBlendAnim>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INpcGroupSequenceBlendAnim>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBlendOutAnimVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INpcGroupSequenceBlendAnim>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBlendOutAnimVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ISetNpcSequencePerform> EndISetNpcSequencePerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetNpcSequencePerform>(builder.EndTable());
	}

	public ISetNpcSequencePerformT UnPack()
	{
		ISetNpcSequencePerformT setNpcSequencePerformT = new ISetNpcSequencePerformT();
		UnPackTo(setNpcSequencePerformT);
		return setNpcSequencePerformT;
	}

	public void UnPackTo(ISetNpcSequencePerformT _o)
	{
		_o.Type = Type;
		_o.Sequence = Sequence;
		_o.PlaySettings = new List<INpcGroupSequencePlaySettingT>();
		for (int i = 0; i < PlaySettingsLength; i++)
		{
			_o.PlaySettings.Add(PlaySettings(i).HasValue ? PlaySettings(i).Value.UnPack() : null);
		}
		_o.Binding = (Binding.HasValue ? Binding.Value.UnPack() : null);
		_o.BlendOutAnim = new List<INpcGroupSequenceBlendAnimT>();
		for (int j = 0; j < BlendOutAnimLength; j++)
		{
			_o.BlendOutAnim.Add(BlendOutAnim(j).HasValue ? BlendOutAnim(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISetNpcSequencePerform> Pack(FlatBufferBuilder builder, ISetNpcSequencePerformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sequenceOffset = ((_o.Sequence == null) ? default(StringOffset) : builder.CreateString(_o.Sequence));
		VectorOffset playSettingsOffset = default;
		if (_o.PlaySettings != null)
		{
			Offset<INpcGroupSequencePlaySetting>[] array = new Offset<INpcGroupSequencePlaySetting>[_o.PlaySettings.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INpcGroupSequencePlaySetting.Pack(builder, _o.PlaySettings[i]);
			}
			playSettingsOffset = CreatePlaySettingsVector(builder, array);
		}
		Offset<INpcGroupSequenceStaticEntityBinding> bindingOffset = ((_o.Binding == null) ? default(Offset<INpcGroupSequenceStaticEntityBinding>) : INpcGroupSequenceStaticEntityBinding.Pack(builder, _o.Binding));
		VectorOffset blendOutAnimOffset = default;
		if (_o.BlendOutAnim != null)
		{
			Offset<INpcGroupSequenceBlendAnim>[] array2 = new Offset<INpcGroupSequenceBlendAnim>[_o.BlendOutAnim.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = INpcGroupSequenceBlendAnim.Pack(builder, _o.BlendOutAnim[j]);
			}
			blendOutAnimOffset = CreateBlendOutAnimVector(builder, array2);
		}
		return CreateISetNpcSequencePerform(builder, _o.Type, sequenceOffset, playSettingsOffset, bindingOffset, blendOutAnimOffset, _o.NullMask);
	}
}
