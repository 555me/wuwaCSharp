using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DrinkMixRole : IMessage<DrinkMixRole>, IMessage, IEquatable<DrinkMixRole>, IDeepCloneable<DrinkMixRole>, IBufferMessage
{
	private static readonly MessageParser<DrinkMixRole> _parser = new MessageParser<DrinkMixRole>((Func<DrinkMixRole>)(() => new DrinkMixRole()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int FirstPassFieldNumber = 2;

	private bool firstPass_;

	public const int MaxLikeFieldNumber = 3;

	private bool maxLike_;

	public const int RewardGetFieldNumber = 4;

	private bool rewardGet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DrinkMixRole> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FirstPass
	{
		get
		{
			return firstPass_;
		}
		set
		{
			firstPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MaxLike
	{
		get
		{
			return maxLike_;
		}
		set
		{
			maxLike_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RewardGet
	{
		get
		{
			return rewardGet_;
		}
		set
		{
			rewardGet_ = value;
		}
	}

	public static DrinkMixRole Create()
	{
		return new DrinkMixRole();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrinkMixRole()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrinkMixRole(DrinkMixRole other)
		: this()
	{
		roleId_ = other.roleId_;
		firstPass_ = other.firstPass_;
		maxLike_ = other.maxLike_;
		rewardGet_ = other.rewardGet_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrinkMixRole Clone()
	{
		return new DrinkMixRole(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DrinkMixRole);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DrinkMixRole other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (FirstPass != other.FirstPass)
		{
			return false;
		}
		if (MaxLike != other.MaxLike)
		{
			return false;
		}
		if (RewardGet != other.RewardGet)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (FirstPass)
		{
			num ^= FirstPass.GetHashCode();
		}
		if (MaxLike)
		{
			num ^= MaxLike.GetHashCode();
		}
		if (RewardGet)
		{
			num ^= RewardGet.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (FirstPass)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(FirstPass);
		}
		if (MaxLike)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(MaxLike);
		}
		if (RewardGet)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(RewardGet);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (FirstPass)
		{
			num += 2;
		}
		if (MaxLike)
		{
			num += 2;
		}
		if (RewardGet)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DrinkMixRole other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.FirstPass)
			{
				FirstPass = other.FirstPass;
			}
			if (other.MaxLike)
			{
				MaxLike = other.MaxLike;
			}
			if (other.RewardGet)
			{
				RewardGet = other.RewardGet;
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				FirstPass = input.ReadBool();
				break;
			case 24u:
				MaxLike = input.ReadBool();
				break;
			case 32u:
				RewardGet = input.ReadBool();
				break;
			}
		}
	}
}
