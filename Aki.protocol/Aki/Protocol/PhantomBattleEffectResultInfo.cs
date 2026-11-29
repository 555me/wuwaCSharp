using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleEffectResultInfo : IMessage<PhantomBattleEffectResultInfo>, IMessage, IEquatable<PhantomBattleEffectResultInfo>, IDeepCloneable<PhantomBattleEffectResultInfo>, IBufferMessage
{
	public enum PhantomBattleResultCtxOneofCase
	{
		None = 0,
		PhantomBattleDealEffectCtx = 1,
		NpcPhantomBattleDealEffectCtx = 2,
		PhantomBattleAddBuffEffectCtx = 3,
		PhantomBattleCardSelectEffectCtx = 5,
		NpcPhantomBattleCardSelectEffectCtx = 6,
		NpcPhantomBattleAreaLockEffectCtx = 7,
		PhantomBattleCopyCardEffectCtx = 9,
		PhantomBattleDestroyCardEffectCtx = 10,
		PhantomBattleTakeTargetAttrEffectCtx = 11,
		PhantomBattleFactorsEffectCtx = 12,
		PhantomBattleCallCardEffectCtx = 13,
		PhantomBattleDirectDamage = 14,
		PhantomBattleReconstruct = 15
	}

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 4;

	private ErrorCode result_;

	public const int PhantomBattleDealEffectCtxFieldNumber = 1;

	public const int NpcPhantomBattleDealEffectCtxFieldNumber = 2;

	public const int PhantomBattleAddBuffEffectCtxFieldNumber = 3;

	public const int PhantomBattleCardSelectEffectCtxFieldNumber = 5;

	public const int NpcPhantomBattleCardSelectEffectCtxFieldNumber = 6;

	public const int NpcPhantomBattleAreaLockEffectCtxFieldNumber = 7;

	public const int PhantomBattleCopyCardEffectCtxFieldNumber = 9;

	public const int PhantomBattleDestroyCardEffectCtxFieldNumber = 10;

	public const int PhantomBattleTakeTargetAttrEffectCtxFieldNumber = 11;

	public const int PhantomBattleFactorsEffectCtxFieldNumber = 12;

	public const int PhantomBattleCallCardEffectCtxFieldNumber = 13;

	public const int PhantomBattleDirectDamageFieldNumber = 14;

	public const int PhantomBattleReconstructFieldNumber = 15;

	private object phantomBattleResultCtx_;

	private PhantomBattleResultCtxOneofCase phantomBattleResultCtxCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealEffectCtx PhantomBattleDealEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleDealEffectCtx)
			{
				return null;
			}
			return (PhantomBattleDealEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleDealEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleDealEffectCtx NpcPhantomBattleDealEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.NpcPhantomBattleDealEffectCtx)
			{
				return null;
			}
			return (NpcPhantomBattleDealEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.NpcPhantomBattleDealEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAddBuffEffectCtx PhantomBattleAddBuffEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleAddBuffEffectCtx)
			{
				return null;
			}
			return (PhantomBattleAddBuffEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleAddBuffEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSelectEffectCtx PhantomBattleCardSelectEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleCardSelectEffectCtx)
			{
				return null;
			}
			return (PhantomBattleCardSelectEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleCardSelectEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardSelectEffectCtx NpcPhantomBattleCardSelectEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.NpcPhantomBattleCardSelectEffectCtx)
			{
				return null;
			}
			return (NpcPhantomBattleCardSelectEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.NpcPhantomBattleCardSelectEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleAreaLockEffectCtx NpcPhantomBattleAreaLockEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.NpcPhantomBattleAreaLockEffectCtx)
			{
				return null;
			}
			return (NpcPhantomBattleAreaLockEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.NpcPhantomBattleAreaLockEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCopyCardEffectCtx PhantomBattleCopyCardEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleCopyCardEffectCtx)
			{
				return null;
			}
			return (PhantomBattleCopyCardEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleCopyCardEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDestroyCardEffectCtx PhantomBattleDestroyCardEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleDestroyCardEffectCtx)
			{
				return null;
			}
			return (PhantomBattleDestroyCardEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleDestroyCardEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleTakeTargetAttrEffectCtx PhantomBattleTakeTargetAttrEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleTakeTargetAttrEffectCtx)
			{
				return null;
			}
			return (PhantomBattleTakeTargetAttrEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleTakeTargetAttrEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFactorsEffectCtx PhantomBattleFactorsEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleFactorsEffectCtx)
			{
				return null;
			}
			return (PhantomBattleFactorsEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleFactorsEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardEffectCtx PhantomBattleCallCardEffectCtx
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleCallCardEffectCtx)
			{
				return null;
			}
			return (PhantomBattleCallCardEffectCtx)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleCallCardEffectCtx : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDirectDamage PhantomBattleDirectDamage
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleDirectDamage)
			{
				return null;
			}
			return (PhantomBattleDirectDamage)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleDirectDamage : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstruct PhantomBattleReconstruct
	{
		get
		{
			if (phantomBattleResultCtxCase_ != PhantomBattleResultCtxOneofCase.PhantomBattleReconstruct)
			{
				return null;
			}
			return (PhantomBattleReconstruct)phantomBattleResultCtx_;
		}
		set
		{
			phantomBattleResultCtx_ = value;
			phantomBattleResultCtxCase_ = ((value != null) ? PhantomBattleResultCtxOneofCase.PhantomBattleReconstruct : PhantomBattleResultCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleResultCtxOneofCase PhantomBattleResultCtxCase => phantomBattleResultCtxCase_;

	public static PhantomBattleEffectResultInfo Create()
	{
		return new PhantomBattleEffectResultInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEffectResultInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEffectResultInfo(PhantomBattleEffectResultInfo other)
		: this()
	{
		result_ = other.result_;
		switch (other.PhantomBattleResultCtxCase)
		{
		case PhantomBattleResultCtxOneofCase.PhantomBattleDealEffectCtx:
			PhantomBattleDealEffectCtx = other.PhantomBattleDealEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.NpcPhantomBattleDealEffectCtx:
			NpcPhantomBattleDealEffectCtx = other.NpcPhantomBattleDealEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleAddBuffEffectCtx:
			PhantomBattleAddBuffEffectCtx = other.PhantomBattleAddBuffEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleCardSelectEffectCtx:
			PhantomBattleCardSelectEffectCtx = other.PhantomBattleCardSelectEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.NpcPhantomBattleCardSelectEffectCtx:
			NpcPhantomBattleCardSelectEffectCtx = other.NpcPhantomBattleCardSelectEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.NpcPhantomBattleAreaLockEffectCtx:
			NpcPhantomBattleAreaLockEffectCtx = other.NpcPhantomBattleAreaLockEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleCopyCardEffectCtx:
			PhantomBattleCopyCardEffectCtx = other.PhantomBattleCopyCardEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleDestroyCardEffectCtx:
			PhantomBattleDestroyCardEffectCtx = other.PhantomBattleDestroyCardEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleTakeTargetAttrEffectCtx:
			PhantomBattleTakeTargetAttrEffectCtx = other.PhantomBattleTakeTargetAttrEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleFactorsEffectCtx:
			PhantomBattleFactorsEffectCtx = other.PhantomBattleFactorsEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleCallCardEffectCtx:
			PhantomBattleCallCardEffectCtx = other.PhantomBattleCallCardEffectCtx.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleDirectDamage:
			PhantomBattleDirectDamage = other.PhantomBattleDirectDamage.Clone();
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleReconstruct:
			PhantomBattleReconstruct = other.PhantomBattleReconstruct.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEffectResultInfo Clone()
	{
		return new PhantomBattleEffectResultInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPhantomBattleResultCtx()
	{
		phantomBattleResultCtxCase_ = PhantomBattleResultCtxOneofCase.None;
		phantomBattleResultCtx_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleEffectResultInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleEffectResultInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Result != other.Result)
		{
			return false;
		}
		if (!object.Equals(PhantomBattleDealEffectCtx, other.PhantomBattleDealEffectCtx))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleDealEffectCtx, other.NpcPhantomBattleDealEffectCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleAddBuffEffectCtx, other.PhantomBattleAddBuffEffectCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleCardSelectEffectCtx, other.PhantomBattleCardSelectEffectCtx))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleCardSelectEffectCtx, other.NpcPhantomBattleCardSelectEffectCtx))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleAreaLockEffectCtx, other.NpcPhantomBattleAreaLockEffectCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleCopyCardEffectCtx, other.PhantomBattleCopyCardEffectCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleDestroyCardEffectCtx, other.PhantomBattleDestroyCardEffectCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleTakeTargetAttrEffectCtx, other.PhantomBattleTakeTargetAttrEffectCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleFactorsEffectCtx, other.PhantomBattleFactorsEffectCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleCallCardEffectCtx, other.PhantomBattleCallCardEffectCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleDirectDamage, other.PhantomBattleDirectDamage))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleReconstruct, other.PhantomBattleReconstruct))
		{
			return false;
		}
		if (PhantomBattleResultCtxCase != other.PhantomBattleResultCtxCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != ErrorCode.Success)
		{
			num ^= Result.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDealEffectCtx)
		{
			num ^= PhantomBattleDealEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleDealEffectCtx)
		{
			num ^= NpcPhantomBattleDealEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleAddBuffEffectCtx)
		{
			num ^= PhantomBattleAddBuffEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCardSelectEffectCtx)
		{
			num ^= PhantomBattleCardSelectEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleCardSelectEffectCtx)
		{
			num ^= NpcPhantomBattleCardSelectEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleAreaLockEffectCtx)
		{
			num ^= NpcPhantomBattleAreaLockEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCopyCardEffectCtx)
		{
			num ^= PhantomBattleCopyCardEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDestroyCardEffectCtx)
		{
			num ^= PhantomBattleDestroyCardEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleTakeTargetAttrEffectCtx)
		{
			num ^= PhantomBattleTakeTargetAttrEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleFactorsEffectCtx)
		{
			num ^= PhantomBattleFactorsEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCallCardEffectCtx)
		{
			num ^= PhantomBattleCallCardEffectCtx.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDirectDamage)
		{
			num ^= PhantomBattleDirectDamage.GetHashCode();
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleReconstruct)
		{
			num ^= PhantomBattleReconstruct.GetHashCode();
		}
		num ^= (int)phantomBattleResultCtxCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDealEffectCtx)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PhantomBattleDealEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleDealEffectCtx)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleDealEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleAddBuffEffectCtx)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)PhantomBattleAddBuffEffectCtx);
		}
		if (Result != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Result);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCardSelectEffectCtx)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)PhantomBattleCardSelectEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleCardSelectEffectCtx)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleCardSelectEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleAreaLockEffectCtx)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleAreaLockEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCopyCardEffectCtx)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)PhantomBattleCopyCardEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDestroyCardEffectCtx)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PhantomBattleDestroyCardEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleTakeTargetAttrEffectCtx)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)PhantomBattleTakeTargetAttrEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleFactorsEffectCtx)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)PhantomBattleFactorsEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCallCardEffectCtx)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)PhantomBattleCallCardEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDirectDamage)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)PhantomBattleDirectDamage);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleReconstruct)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)PhantomBattleReconstruct);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Result);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDealEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleDealEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleDealEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleDealEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleAddBuffEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleAddBuffEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCardSelectEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleCardSelectEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleCardSelectEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleCardSelectEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleAreaLockEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleAreaLockEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCopyCardEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleCopyCardEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDestroyCardEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleDestroyCardEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleTakeTargetAttrEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleTakeTargetAttrEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleFactorsEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleFactorsEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCallCardEffectCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleCallCardEffectCtx);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDirectDamage)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleDirectDamage);
		}
		if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleReconstruct)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleReconstruct);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleEffectResultInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Result != ErrorCode.Success)
		{
			Result = other.Result;
		}
		switch (other.PhantomBattleResultCtxCase)
		{
		case PhantomBattleResultCtxOneofCase.PhantomBattleDealEffectCtx:
			if (PhantomBattleDealEffectCtx == null)
			{
				PhantomBattleDealEffectCtx = new PhantomBattleDealEffectCtx();
			}
			PhantomBattleDealEffectCtx.MergeFrom(other.PhantomBattleDealEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.NpcPhantomBattleDealEffectCtx:
			if (NpcPhantomBattleDealEffectCtx == null)
			{
				NpcPhantomBattleDealEffectCtx = new NpcPhantomBattleDealEffectCtx();
			}
			NpcPhantomBattleDealEffectCtx.MergeFrom(other.NpcPhantomBattleDealEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleAddBuffEffectCtx:
			if (PhantomBattleAddBuffEffectCtx == null)
			{
				PhantomBattleAddBuffEffectCtx = new PhantomBattleAddBuffEffectCtx();
			}
			PhantomBattleAddBuffEffectCtx.MergeFrom(other.PhantomBattleAddBuffEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleCardSelectEffectCtx:
			if (PhantomBattleCardSelectEffectCtx == null)
			{
				PhantomBattleCardSelectEffectCtx = new PhantomBattleCardSelectEffectCtx();
			}
			PhantomBattleCardSelectEffectCtx.MergeFrom(other.PhantomBattleCardSelectEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.NpcPhantomBattleCardSelectEffectCtx:
			if (NpcPhantomBattleCardSelectEffectCtx == null)
			{
				NpcPhantomBattleCardSelectEffectCtx = new NpcPhantomBattleCardSelectEffectCtx();
			}
			NpcPhantomBattleCardSelectEffectCtx.MergeFrom(other.NpcPhantomBattleCardSelectEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.NpcPhantomBattleAreaLockEffectCtx:
			if (NpcPhantomBattleAreaLockEffectCtx == null)
			{
				NpcPhantomBattleAreaLockEffectCtx = new NpcPhantomBattleAreaLockEffectCtx();
			}
			NpcPhantomBattleAreaLockEffectCtx.MergeFrom(other.NpcPhantomBattleAreaLockEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleCopyCardEffectCtx:
			if (PhantomBattleCopyCardEffectCtx == null)
			{
				PhantomBattleCopyCardEffectCtx = new PhantomBattleCopyCardEffectCtx();
			}
			PhantomBattleCopyCardEffectCtx.MergeFrom(other.PhantomBattleCopyCardEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleDestroyCardEffectCtx:
			if (PhantomBattleDestroyCardEffectCtx == null)
			{
				PhantomBattleDestroyCardEffectCtx = new PhantomBattleDestroyCardEffectCtx();
			}
			PhantomBattleDestroyCardEffectCtx.MergeFrom(other.PhantomBattleDestroyCardEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleTakeTargetAttrEffectCtx:
			if (PhantomBattleTakeTargetAttrEffectCtx == null)
			{
				PhantomBattleTakeTargetAttrEffectCtx = new PhantomBattleTakeTargetAttrEffectCtx();
			}
			PhantomBattleTakeTargetAttrEffectCtx.MergeFrom(other.PhantomBattleTakeTargetAttrEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleFactorsEffectCtx:
			if (PhantomBattleFactorsEffectCtx == null)
			{
				PhantomBattleFactorsEffectCtx = new PhantomBattleFactorsEffectCtx();
			}
			PhantomBattleFactorsEffectCtx.MergeFrom(other.PhantomBattleFactorsEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleCallCardEffectCtx:
			if (PhantomBattleCallCardEffectCtx == null)
			{
				PhantomBattleCallCardEffectCtx = new PhantomBattleCallCardEffectCtx();
			}
			PhantomBattleCallCardEffectCtx.MergeFrom(other.PhantomBattleCallCardEffectCtx);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleDirectDamage:
			if (PhantomBattleDirectDamage == null)
			{
				PhantomBattleDirectDamage = new PhantomBattleDirectDamage();
			}
			PhantomBattleDirectDamage.MergeFrom(other.PhantomBattleDirectDamage);
			break;
		case PhantomBattleResultCtxOneofCase.PhantomBattleReconstruct:
			if (PhantomBattleReconstruct == null)
			{
				PhantomBattleReconstruct = new PhantomBattleReconstruct();
			}
			PhantomBattleReconstruct.MergeFrom(other.PhantomBattleReconstruct);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
			{
				PhantomBattleDealEffectCtx phantomBattleDealEffectCtx = new PhantomBattleDealEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDealEffectCtx)
				{
					phantomBattleDealEffectCtx.MergeFrom(PhantomBattleDealEffectCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleDealEffectCtx);
				PhantomBattleDealEffectCtx = phantomBattleDealEffectCtx;
				break;
			}
			case 18u:
			{
				NpcPhantomBattleDealEffectCtx npcPhantomBattleDealEffectCtx = new NpcPhantomBattleDealEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleDealEffectCtx)
				{
					npcPhantomBattleDealEffectCtx.MergeFrom(NpcPhantomBattleDealEffectCtx);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleDealEffectCtx);
				NpcPhantomBattleDealEffectCtx = npcPhantomBattleDealEffectCtx;
				break;
			}
			case 26u:
			{
				PhantomBattleAddBuffEffectCtx phantomBattleAddBuffEffectCtx = new PhantomBattleAddBuffEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleAddBuffEffectCtx)
				{
					phantomBattleAddBuffEffectCtx.MergeFrom(PhantomBattleAddBuffEffectCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleAddBuffEffectCtx);
				PhantomBattleAddBuffEffectCtx = phantomBattleAddBuffEffectCtx;
				break;
			}
			case 32u:
				Result = (ErrorCode)input.ReadEnum();
				break;
			case 42u:
			{
				PhantomBattleCardSelectEffectCtx phantomBattleCardSelectEffectCtx = new PhantomBattleCardSelectEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCardSelectEffectCtx)
				{
					phantomBattleCardSelectEffectCtx.MergeFrom(PhantomBattleCardSelectEffectCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleCardSelectEffectCtx);
				PhantomBattleCardSelectEffectCtx = phantomBattleCardSelectEffectCtx;
				break;
			}
			case 50u:
			{
				NpcPhantomBattleCardSelectEffectCtx npcPhantomBattleCardSelectEffectCtx = new NpcPhantomBattleCardSelectEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleCardSelectEffectCtx)
				{
					npcPhantomBattleCardSelectEffectCtx.MergeFrom(NpcPhantomBattleCardSelectEffectCtx);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleCardSelectEffectCtx);
				NpcPhantomBattleCardSelectEffectCtx = npcPhantomBattleCardSelectEffectCtx;
				break;
			}
			case 58u:
			{
				NpcPhantomBattleAreaLockEffectCtx npcPhantomBattleAreaLockEffectCtx = new NpcPhantomBattleAreaLockEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.NpcPhantomBattleAreaLockEffectCtx)
				{
					npcPhantomBattleAreaLockEffectCtx.MergeFrom(NpcPhantomBattleAreaLockEffectCtx);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleAreaLockEffectCtx);
				NpcPhantomBattleAreaLockEffectCtx = npcPhantomBattleAreaLockEffectCtx;
				break;
			}
			case 74u:
			{
				PhantomBattleCopyCardEffectCtx phantomBattleCopyCardEffectCtx = new PhantomBattleCopyCardEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCopyCardEffectCtx)
				{
					phantomBattleCopyCardEffectCtx.MergeFrom(PhantomBattleCopyCardEffectCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleCopyCardEffectCtx);
				PhantomBattleCopyCardEffectCtx = phantomBattleCopyCardEffectCtx;
				break;
			}
			case 82u:
			{
				PhantomBattleDestroyCardEffectCtx phantomBattleDestroyCardEffectCtx = new PhantomBattleDestroyCardEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDestroyCardEffectCtx)
				{
					phantomBattleDestroyCardEffectCtx.MergeFrom(PhantomBattleDestroyCardEffectCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleDestroyCardEffectCtx);
				PhantomBattleDestroyCardEffectCtx = phantomBattleDestroyCardEffectCtx;
				break;
			}
			case 90u:
			{
				PhantomBattleTakeTargetAttrEffectCtx phantomBattleTakeTargetAttrEffectCtx = new PhantomBattleTakeTargetAttrEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleTakeTargetAttrEffectCtx)
				{
					phantomBattleTakeTargetAttrEffectCtx.MergeFrom(PhantomBattleTakeTargetAttrEffectCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleTakeTargetAttrEffectCtx);
				PhantomBattleTakeTargetAttrEffectCtx = phantomBattleTakeTargetAttrEffectCtx;
				break;
			}
			case 98u:
			{
				PhantomBattleFactorsEffectCtx phantomBattleFactorsEffectCtx = new PhantomBattleFactorsEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleFactorsEffectCtx)
				{
					phantomBattleFactorsEffectCtx.MergeFrom(PhantomBattleFactorsEffectCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleFactorsEffectCtx);
				PhantomBattleFactorsEffectCtx = phantomBattleFactorsEffectCtx;
				break;
			}
			case 106u:
			{
				PhantomBattleCallCardEffectCtx phantomBattleCallCardEffectCtx = new PhantomBattleCallCardEffectCtx();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleCallCardEffectCtx)
				{
					phantomBattleCallCardEffectCtx.MergeFrom(PhantomBattleCallCardEffectCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleCallCardEffectCtx);
				PhantomBattleCallCardEffectCtx = phantomBattleCallCardEffectCtx;
				break;
			}
			case 114u:
			{
				PhantomBattleDirectDamage phantomBattleDirectDamage = new PhantomBattleDirectDamage();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleDirectDamage)
				{
					phantomBattleDirectDamage.MergeFrom(PhantomBattleDirectDamage);
				}
				input.ReadMessage((IMessage)(object)phantomBattleDirectDamage);
				PhantomBattleDirectDamage = phantomBattleDirectDamage;
				break;
			}
			case 122u:
			{
				PhantomBattleReconstruct phantomBattleReconstruct = new PhantomBattleReconstruct();
				if (phantomBattleResultCtxCase_ == PhantomBattleResultCtxOneofCase.PhantomBattleReconstruct)
				{
					phantomBattleReconstruct.MergeFrom(PhantomBattleReconstruct);
				}
				input.ReadMessage((IMessage)(object)phantomBattleReconstruct);
				PhantomBattleReconstruct = phantomBattleReconstruct;
				break;
			}
			}
		}
	}
}
