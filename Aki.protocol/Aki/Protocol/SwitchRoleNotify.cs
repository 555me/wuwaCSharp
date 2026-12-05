using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SwitchRoleNotify)]
public sealed class SwitchRoleNotify : IMessage<SwitchRoleNotify>, IMessage, IEquatable<SwitchRoleNotify>, IDeepCloneable<SwitchRoleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 6;

	private int playerId_;

	public const int UpEntityIdFieldNumber = 12;

	private long upEntityId_;

	public const int DownEntityIdFieldNumber = 11;

	private long downEntityId_;

	public const int OnStageWithoutControlFieldNumber = 14;

	private bool onStageWithoutControl_;

	public const int TransformFieldNumber = 1;

	private Transform transform_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long UpEntityId
	{
		get
		{
			return upEntityId_;
		}
		set
		{
			upEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DownEntityId
	{
		get
		{
			return downEntityId_;
		}
		set
		{
			downEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OnStageWithoutControl
	{
		get
		{
			return onStageWithoutControl_;
		}
		set
		{
			onStageWithoutControl_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Transform Transform
	{
		get
		{
			return transform_;
		}
		set
		{
			transform_ = value;
		}
	}

	public static SwitchRoleNotify Create()
	{
		return new SwitchRoleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchRoleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchRoleNotify(SwitchRoleNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		upEntityId_ = other.upEntityId_;
		downEntityId_ = other.downEntityId_;
		onStageWithoutControl_ = other.onStageWithoutControl_;
		transform_ = ((other.transform_ != null) ? other.transform_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchRoleNotify Clone()
	{
		return new SwitchRoleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SwitchRoleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SwitchRoleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (UpEntityId != other.UpEntityId)
		{
			return false;
		}
		if (DownEntityId != other.DownEntityId)
		{
			return false;
		}
		if (OnStageWithoutControl != other.OnStageWithoutControl)
		{
			return false;
		}
		if (!object.Equals(Transform, other.Transform))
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (UpEntityId != 0L)
		{
			num ^= UpEntityId.GetHashCode();
		}
		if (DownEntityId != 0L)
		{
			num ^= DownEntityId.GetHashCode();
		}
		if (OnStageWithoutControl)
		{
			num ^= OnStageWithoutControl.GetHashCode();
		}
		if (transform_ != null)
		{
			num ^= Transform.GetHashCode();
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
		if (transform_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Transform);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(PlayerId);
		}
		if (DownEntityId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(DownEntityId);
		}
		if (UpEntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(UpEntityId);
		}
		if (OnStageWithoutControl)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(OnStageWithoutControl);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (UpEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UpEntityId);
		}
		if (DownEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DownEntityId);
		}
		if (OnStageWithoutControl)
		{
			num += 2;
		}
		if (transform_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Transform);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SwitchRoleNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.UpEntityId != 0L)
		{
			UpEntityId = other.UpEntityId;
		}
		if (other.DownEntityId != 0L)
		{
			DownEntityId = other.DownEntityId;
		}
		if (other.OnStageWithoutControl)
		{
			OnStageWithoutControl = other.OnStageWithoutControl;
		}
		if (other.transform_ != null)
		{
			if (transform_ == null)
			{
				Transform = new Transform();
			}
			Transform.MergeFrom(other.Transform);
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
				if (transform_ == null)
				{
					Transform = new Transform();
				}
				input.ReadMessage((IMessage)(object)Transform);
				break;
			case 48u:
				PlayerId = input.ReadInt32();
				break;
			case 88u:
				DownEntityId = input.ReadInt64();
				break;
			case 96u:
				UpEntityId = input.ReadInt64();
				break;
			case 112u:
				OnStageWithoutControl = input.ReadBool();
				break;
			}
		}
	}
}
