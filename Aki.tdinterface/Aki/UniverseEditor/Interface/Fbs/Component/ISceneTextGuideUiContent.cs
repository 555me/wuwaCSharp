using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneTextGuideUiContent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidText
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

	public int ActionMappingIconListLength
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

	public int MobileIconListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneTextGuideUiContent GetRootAsISceneTextGuideUiContent(ByteBuffer _bb)
	{
		return GetRootAsISceneTextGuideUiContent(_bb, default);
	}

	public static ISceneTextGuideUiContent GetRootAsISceneTextGuideUiContent(ByteBuffer _bb, ISceneTextGuideUiContent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneTextGuideUiContent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTextBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTextArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public ISceneTextGuideUiActionMappingIcon? ActionMappingIconList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISceneTextGuideUiActionMappingIcon).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string MobileIconList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<ISceneTextGuideUiContent> CreateISceneTextGuideUiContent(FlatBufferBuilder builder, StringOffset TidTextOffset = default(StringOffset), VectorOffset ActionMappingIconListOffset = default(VectorOffset), VectorOffset MobileIconListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMobileIconList(builder, MobileIconListOffset);
		AddActionMappingIconList(builder, ActionMappingIconListOffset);
		AddTidText(builder, TidTextOffset);
		return EndISceneTextGuideUiContent(builder);
	}

	public static void StartISceneTextGuideUiContent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTidText(FlatBufferBuilder builder, StringOffset tidTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTextOffset.Value, 0);
	}

	public static void AddActionMappingIconList(FlatBufferBuilder builder, VectorOffset actionMappingIconListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionMappingIconListOffset.Value, 0);
	}

	public static VectorOffset CreateActionMappingIconListVector(FlatBufferBuilder builder, Offset<ISceneTextGuideUiActionMappingIcon>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionMappingIconListVectorBlock(FlatBufferBuilder builder, Offset<ISceneTextGuideUiActionMappingIcon>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISceneTextGuideUiActionMappingIcon>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionMappingIconListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISceneTextGuideUiActionMappingIcon>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISceneTextGuideUiActionMappingIcon>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionMappingIconListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISceneTextGuideUiActionMappingIcon>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionMappingIconListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMobileIconList(FlatBufferBuilder builder, VectorOffset mobileIconListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, mobileIconListOffset.Value, 0);
	}

	public static VectorOffset CreateMobileIconListVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMobileIconListVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMobileIconListVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMobileIconListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMobileIconListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISceneTextGuideUiContent> EndISceneTextGuideUiContent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneTextGuideUiContent>(builder.EndTable());
	}

	public ISceneTextGuideUiContentT UnPack()
	{
		ISceneTextGuideUiContentT sceneTextGuideUiContentT = new ISceneTextGuideUiContentT();
		UnPackTo(sceneTextGuideUiContentT);
		return sceneTextGuideUiContentT;
	}

	public void UnPackTo(ISceneTextGuideUiContentT _o)
	{
		_o.TidText = TidText;
		_o.ActionMappingIconList = new List<ISceneTextGuideUiActionMappingIconT>();
		for (int i = 0; i < ActionMappingIconListLength; i++)
		{
			_o.ActionMappingIconList.Add(ActionMappingIconList(i).HasValue ? ActionMappingIconList(i).Value.UnPack() : null);
		}
		_o.MobileIconList = new List<string>();
		for (int j = 0; j < MobileIconListLength; j++)
		{
			_o.MobileIconList.Add(MobileIconList(j));
		}
	}

	public static Offset<ISceneTextGuideUiContent> Pack(FlatBufferBuilder builder, ISceneTextGuideUiContentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTextOffset = ((_o.TidText == null) ? default(StringOffset) : builder.CreateString(_o.TidText));
		VectorOffset actionMappingIconListOffset = default;
		if (_o.ActionMappingIconList != null)
		{
			Offset<ISceneTextGuideUiActionMappingIcon>[] array = new Offset<ISceneTextGuideUiActionMappingIcon>[_o.ActionMappingIconList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISceneTextGuideUiActionMappingIcon.Pack(builder, _o.ActionMappingIconList[i]);
			}
			actionMappingIconListOffset = CreateActionMappingIconListVector(builder, array);
		}
		VectorOffset mobileIconListOffset = default;
		if (_o.MobileIconList != null)
		{
			StringOffset[] array2 = new StringOffset[_o.MobileIconList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.MobileIconList[j]);
			}
			mobileIconListOffset = CreateMobileIconListVector(builder, array2);
		}
		return CreateISceneTextGuideUiContent(builder, tidTextOffset, actionMappingIconListOffset, mobileIconListOffset);
	}
}
