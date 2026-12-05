using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangeControlRoleNotify)]
public sealed class ChangeControlRoleNotify : IMessage<ChangeControlRoleNotify>, IMessage, IEquatable<ChangeControlRoleNotify>, IDeepCloneable<ChangeControlRoleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UpIdFieldNumber = 13;

	private long upId_;

	public const int DownIdFieldNumber = 9;

	private long downId_;

	public const int PlayerIdFieldNumber = 3;

	private int playerId_;

	public const int NeedSetLocationFieldNumber = 5;

	private bool needSetLocation_;

	public const int LocationFieldNumber = 4;

	private Vector location_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UpId
	{
		get
		{
			return upId_;
		}
		set
		{
			upId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DownId
	{
		get
		{
			return downId_;
		}
		set
		{
			downId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedSetLocation
	{
		get
		{
			return needSetLocation_;
		}
		set
		{
			needSetLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
		}
	}

	public static ChangeControlRoleNotify Create()
	{
		return new ChangeControlRoleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeControlRoleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeControlRoleNotify(ChangeControlRoleNotify other)
		: this()
	{
		upId_ = other.upId_;
		downId_ = other.downId_;
		playerId_ = other.playerId_;
		needSetLocation_ = other.needSetLocation_;
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeControlRoleNotify Clone()
	{
		return new ChangeControlRoleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangeControlRoleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangeControlRoleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UpId != other.UpId)
		{
			return false;
		}
		if (DownId != other.DownId)
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (NeedSetLocation != other.NeedSetLocation)
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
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
		if (UpId != 0L)
		{
			num ^= UpId.GetHashCode();
		}
		if (DownId != 0L)
		{
			num ^= DownId.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (NeedSetLocation)
		{
			num ^= NeedSetLocation.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PlayerId);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (NeedSetLocation)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(NeedSetLocation);
		}
		if (DownId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(DownId);
		}
		if (UpId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(UpId);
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
		if (UpId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UpId);
		}
		if (DownId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DownId);
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (NeedSetLocation)
		{
			num += 2;
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChangeControlRoleNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UpId != 0L)
		{
			UpId = other.UpId;
		}
		if (other.DownId != 0L)
		{
			DownId = other.DownId;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.NeedSetLocation)
		{
			NeedSetLocation = other.NeedSetLocation;
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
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
			case 24u:
				PlayerId = input.ReadInt32();
				break;
			case 34u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 40u:
				NeedSetLocation = input.ReadBool();
				break;
			case 72u:
				DownId = input.ReadInt64();
				break;
			case 104u:
				UpId = input.ReadInt64();
				break;
			}
		}
	}
}
