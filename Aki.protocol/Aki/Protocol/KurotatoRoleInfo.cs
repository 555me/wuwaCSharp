using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoRoleInfo : IMessage<KurotatoRoleInfo>, IMessage, IEquatable<KurotatoRoleInfo>, IDeepCloneable<KurotatoRoleInfo>, IBufferMessage
{
	private static readonly MessageParser<KurotatoRoleInfo> _parser = new MessageParser<KurotatoRoleInfo>((Func<KurotatoRoleInfo>)(() => new KurotatoRoleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int IsUnlockFieldNumber = 2;

	private bool isUnlock_;

	public const int MaxFinishWaveFieldNumber = 3;

	private int maxFinishWave_;

	public const int InstDataFieldNumber = 4;

	private KurotatoInstInfo instData_;

	public const int KillCountFieldNumber = 5;

	private int killCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KurotatoRoleInfo> Parser => _parser;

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
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxFinishWave
	{
		get
		{
			return maxFinishWave_;
		}
		set
		{
			maxFinishWave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoInstInfo InstData
	{
		get
		{
			return instData_;
		}
		set
		{
			instData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KillCount
	{
		get
		{
			return killCount_;
		}
		set
		{
			killCount_ = value;
		}
	}

	public static KurotatoRoleInfo Create()
	{
		return new KurotatoRoleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRoleInfo(KurotatoRoleInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		isUnlock_ = other.isUnlock_;
		maxFinishWave_ = other.maxFinishWave_;
		instData_ = ((other.instData_ != null) ? other.instData_.Clone() : null);
		killCount_ = other.killCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRoleInfo Clone()
	{
		return new KurotatoRoleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoRoleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoRoleInfo other)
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
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (MaxFinishWave != other.MaxFinishWave)
		{
			return false;
		}
		if (!object.Equals(InstData, other.InstData))
		{
			return false;
		}
		if (KillCount != other.KillCount)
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
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (MaxFinishWave != 0)
		{
			num ^= MaxFinishWave.GetHashCode();
		}
		if (instData_ != null)
		{
			num ^= InstData.GetHashCode();
		}
		if (KillCount != 0)
		{
			num ^= KillCount.GetHashCode();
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
		if (IsUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnlock);
		}
		if (MaxFinishWave != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxFinishWave);
		}
		if (instData_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)InstData);
		}
		if (KillCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(KillCount);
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
		if (IsUnlock)
		{
			num += 2;
		}
		if (MaxFinishWave != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFinishWave);
		}
		if (instData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InstData);
		}
		if (KillCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoRoleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.IsUnlock)
		{
			IsUnlock = other.IsUnlock;
		}
		if (other.MaxFinishWave != 0)
		{
			MaxFinishWave = other.MaxFinishWave;
		}
		if (other.instData_ != null)
		{
			if (instData_ == null)
			{
				InstData = new KurotatoInstInfo();
			}
			InstData.MergeFrom(other.InstData);
		}
		if (other.KillCount != 0)
		{
			KillCount = other.KillCount;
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
			case 8u:
				RoleId = input.ReadInt32();
				break;
			case 16u:
				IsUnlock = input.ReadBool();
				break;
			case 24u:
				MaxFinishWave = input.ReadInt32();
				break;
			case 34u:
				if (instData_ == null)
				{
					InstData = new KurotatoInstInfo();
				}
				input.ReadMessage((IMessage)(object)InstData);
				break;
			case 40u:
				KillCount = input.ReadInt32();
				break;
			}
		}
	}
}
