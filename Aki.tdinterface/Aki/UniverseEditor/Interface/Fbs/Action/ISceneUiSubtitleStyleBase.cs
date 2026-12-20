using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitleStyleBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSceneUiSubtitlePosition PositionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSceneUiSubtitlePosition.NONE;
			}
			return (TSceneUiSubtitlePosition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool LockFacingCamera
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsOccluded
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

	public ISceneUiSubtitleLocalizationConfig? LocalizationConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISceneUiSubtitleLocalizationConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ESceneUiSubtitleStyleType Type
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
			}
			return (ESceneUiSubtitleStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISceneUiSubtitleStyleBase GetRootAsISceneUiSubtitleStyleBase(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitleStyleBase(_bb, default);
	}

	public static ISceneUiSubtitleStyleBase GetRootAsISceneUiSubtitleStyleBase(ByteBuffer _bb, ISceneUiSubtitleStyleBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitleStyleBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Position<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitlePosition PositionAsISceneUiSubtitlePosition()
	{
		return this.Position<ISceneUiSubtitlePosition>().Value;
	}

	public ISceneUiSubtitlePositionEntity PositionAsISceneUiSubtitlePositionEntity()
	{
		return this.Position<ISceneUiSubtitlePositionEntity>().Value;
	}
}
