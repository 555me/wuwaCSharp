using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsCtx : IMessage<SurvivorsCtx>, IMessage, IEquatable<SurvivorsCtx>, IDeepCloneable<SurvivorsCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ContinueFieldNumber = 1;

	private bool continue_;

	public const int LevelIdFieldNumber = 2;

	private int levelId_;

	public const int InfiniteModeFieldNumber = 3;

	private bool infiniteMode_;

	public const int WeaponIdFieldNumber = 4;

	private int weaponId_;

	public const int RoleIdFieldNumber = 5;

	private int roleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Continue
	{
		get
		{
			return continue_;
		}
		set
		{
			continue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InfiniteMode
	{
		get
		{
			return infiniteMode_;
		}
		set
		{
			infiniteMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponId
	{
		get
		{
			return weaponId_;
		}
		set
		{
			weaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	public static SurvivorsCtx Create()
	{
		return new SurvivorsCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsCtx(SurvivorsCtx other)
		: this()
	{
		continue_ = other.continue_;
		levelId_ = other.levelId_;
		infiniteMode_ = other.infiniteMode_;
		weaponId_ = other.weaponId_;
		roleId_ = other.roleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsCtx Clone()
	{
		return new SurvivorsCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Continue != other.Continue)
		{
			return false;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (InfiniteMode != other.InfiniteMode)
		{
			return false;
		}
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (RoleId != other.RoleId)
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
		if (Continue)
		{
			num ^= Continue.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (InfiniteMode)
		{
			num ^= InfiniteMode.GetHashCode();
		}
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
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
		if (Continue)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(Continue);
		}
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LevelId);
		}
		if (InfiniteMode)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(InfiniteMode);
		}
		if (WeaponId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(WeaponId);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RoleId);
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
		if (Continue)
		{
			num += 2;
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (InfiniteMode)
		{
			num += 2;
		}
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsCtx other)
	{
		if (other != null)
		{
			if (other.Continue)
			{
				Continue = other.Continue;
			}
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.InfiniteMode)
			{
				InfiniteMode = other.InfiniteMode;
			}
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 8u:
				Continue = input.ReadBool();
				break;
			case 16u:
				LevelId = input.ReadInt32();
				break;
			case 24u:
				InfiniteMode = input.ReadBool();
				break;
			case 32u:
				WeaponId = input.ReadInt32();
				break;
			case 40u:
				RoleId = input.ReadInt32();
				break;
			}
		}
	}
}
