using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneTextGuideUiActionMappingIcon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ActionName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneTextGuideUiActionMappingIcon GetRootAsISceneTextGuideUiActionMappingIcon(ByteBuffer _bb)
	{
		return GetRootAsISceneTextGuideUiActionMappingIcon(_bb, default);
	}

	public static ISceneTextGuideUiActionMappingIcon GetRootAsISceneTextGuideUiActionMappingIcon(ByteBuffer _bb, ISceneTextGuideUiActionMappingIcon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneTextGuideUiActionMappingIcon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActionNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetActionNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISceneTextGuideUiActionMappingIcon> CreateISceneTextGuideUiActionMappingIcon(FlatBufferBuilder builder, int Id = 0, StringOffset ActionNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActionName(builder, ActionNameOffset);
		AddId(builder, Id);
		return EndISceneTextGuideUiActionMappingIcon(builder);
	}

	public static void StartISceneTextGuideUiActionMappingIcon(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddActionName(FlatBufferBuilder builder, StringOffset actionNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionNameOffset.Value, 0);
	}

	public static Offset<ISceneTextGuideUiActionMappingIcon> EndISceneTextGuideUiActionMappingIcon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneTextGuideUiActionMappingIcon>(builder.EndTable());
	}

	public ISceneTextGuideUiActionMappingIconT UnPack()
	{
		ISceneTextGuideUiActionMappingIconT sceneTextGuideUiActionMappingIconT = new ISceneTextGuideUiActionMappingIconT();
		UnPackTo(sceneTextGuideUiActionMappingIconT);
		return sceneTextGuideUiActionMappingIconT;
	}

	public void UnPackTo(ISceneTextGuideUiActionMappingIconT _o)
	{
		_o.Id = Id;
		_o.ActionName = ActionName;
	}

	public static Offset<ISceneTextGuideUiActionMappingIcon> Pack(FlatBufferBuilder builder, ISceneTextGuideUiActionMappingIconT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset actionNameOffset = ((_o.ActionName == null) ? default(StringOffset) : builder.CreateString(_o.ActionName));
		return CreateISceneTextGuideUiActionMappingIcon(builder, _o.Id, actionNameOffset);
	}
}
