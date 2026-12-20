using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerRoleMontagePlayRender : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERenderPlayerRoleMontageControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERenderPlayerRoleMontageControlType.Play;
			}
			return (ERenderPlayerRoleMontageControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMainCharacterSkin MainCharacterSkin
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EMainCharacterSkin.Uniform;
			}
			return (EMainCharacterSkin)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string RoleAbp
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IMontageId? MontageId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FaceExpressionId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float LoopDuration
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int RepeatTimes
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool CanBeInterruptedByInput
	{
		get
		{
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPlayerRoleMontagePlayRender GetRootAsIPlayerRoleMontagePlayRender(ByteBuffer _bb)
	{
		return GetRootAsIPlayerRoleMontagePlayRender(_bb, default);
	}

	public static IPlayerRoleMontagePlayRender GetRootAsIPlayerRoleMontagePlayRender(ByteBuffer _bb, IPlayerRoleMontagePlayRender obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerRoleMontagePlayRender __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
