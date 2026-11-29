using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SwitchRoleRequest)]
public sealed class SwitchRoleRequest : IMessage<SwitchRoleRequest>, IMessage, IEquatable<SwitchRoleRequest>, IDeepCloneable<SwitchRoleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 3;

	private int roleId_;

	public const int SwitchTypeFieldNumber = 11;

	private SwitchRoleType switchType_;

	public const int OnStageWithoutControlFieldNumber = 15;

	private bool onStageWithoutControl_;

	public const int TransformFieldNumber = 2;

	private Transform transform_;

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
	public SwitchRoleType SwitchType
	{
		get
		{
			return switchType_;
		}
		set
		{
			switchType_ = value;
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

	public static SwitchRoleRequest Create()
	{
		return new SwitchRoleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchRoleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchRoleRequest(SwitchRoleRequest other)
		: this()
	{
		roleId_ = other.roleId_;
		switchType_ = other.switchType_;
		onStageWithoutControl_ = other.onStageWithoutControl_;
		transform_ = ((other.transform_ != null) ? other.transform_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchRoleRequest Clone()
	{
		return new SwitchRoleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SwitchRoleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SwitchRoleRequest other)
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
		if (SwitchType != other.SwitchType)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (SwitchType != SwitchRoleType.SignleWorld)
		{
			num ^= SwitchType.GetHashCode();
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
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Transform);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoleId);
		}
		if (SwitchType != SwitchRoleType.SignleWorld)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)SwitchType);
		}
		if (OnStageWithoutControl)
		{
			output.WriteRawTag((byte)120);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (SwitchType != SwitchRoleType.SignleWorld)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SwitchType);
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
	public void MergeFrom(SwitchRoleRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.SwitchType != SwitchRoleType.SignleWorld)
		{
			SwitchType = other.SwitchType;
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
			case 18u:
				if (transform_ == null)
				{
					Transform = new Transform();
				}
				input.ReadMessage((IMessage)(object)Transform);
				break;
			case 24u:
				RoleId = input.ReadInt32();
				break;
			case 88u:
				SwitchType = (SwitchRoleType)input.ReadEnum();
				break;
			case 120u:
				OnStageWithoutControl = input.ReadBool();
				break;
			}
		}
	}
}
