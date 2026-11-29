using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorAnimInfo : IMessage<MotorAnimInfo>, IMessage, IEquatable<MotorAnimInfo>, IDeepCloneable<MotorAnimInfo>, IBufferMessage
{
	private static readonly MessageParser<MotorAnimInfo> _parser = new MessageParser<MotorAnimInfo>((Func<MotorAnimInfo>)(() => new MotorAnimInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FrontWheelInfoFieldNumber = 1;

	private MotorWheelInfo frontWheelInfo_;

	public const int BackWheelInfoFieldNumber = 2;

	private MotorWheelInfo backWheelInfo_;

	public const int IsBeingImpactedFieldNumber = 3;

	private bool isBeingImpacted_;

	public const int ImpactedVelocityFieldNumber = 4;

	private Vector impactedVelocity_;

	public const int ImpactedNormalFieldNumber = 5;

	private Vector impactedNormal_;

	public const int MoveMixFieldNumber = 6;

	private Vector moveMix_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorAnimInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorWheelInfo FrontWheelInfo
	{
		get
		{
			return frontWheelInfo_;
		}
		set
		{
			frontWheelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorWheelInfo BackWheelInfo
	{
		get
		{
			return backWheelInfo_;
		}
		set
		{
			backWheelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBeingImpacted
	{
		get
		{
			return isBeingImpacted_;
		}
		set
		{
			isBeingImpacted_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector ImpactedVelocity
	{
		get
		{
			return impactedVelocity_;
		}
		set
		{
			impactedVelocity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector ImpactedNormal
	{
		get
		{
			return impactedNormal_;
		}
		set
		{
			impactedNormal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector MoveMix
	{
		get
		{
			return moveMix_;
		}
		set
		{
			moveMix_ = value;
		}
	}

	public static MotorAnimInfo Create()
	{
		return new MotorAnimInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorAnimInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorAnimInfo(MotorAnimInfo other)
		: this()
	{
		frontWheelInfo_ = ((other.frontWheelInfo_ != null) ? other.frontWheelInfo_.Clone() : null);
		backWheelInfo_ = ((other.backWheelInfo_ != null) ? other.backWheelInfo_.Clone() : null);
		isBeingImpacted_ = other.isBeingImpacted_;
		impactedVelocity_ = ((other.impactedVelocity_ != null) ? other.impactedVelocity_.Clone() : null);
		impactedNormal_ = ((other.impactedNormal_ != null) ? other.impactedNormal_.Clone() : null);
		moveMix_ = ((other.moveMix_ != null) ? other.moveMix_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorAnimInfo Clone()
	{
		return new MotorAnimInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorAnimInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorAnimInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FrontWheelInfo, other.FrontWheelInfo))
		{
			return false;
		}
		if (!object.Equals(BackWheelInfo, other.BackWheelInfo))
		{
			return false;
		}
		if (IsBeingImpacted != other.IsBeingImpacted)
		{
			return false;
		}
		if (!object.Equals(ImpactedVelocity, other.ImpactedVelocity))
		{
			return false;
		}
		if (!object.Equals(ImpactedNormal, other.ImpactedNormal))
		{
			return false;
		}
		if (!object.Equals(MoveMix, other.MoveMix))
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
		if (frontWheelInfo_ != null)
		{
			num ^= FrontWheelInfo.GetHashCode();
		}
		if (backWheelInfo_ != null)
		{
			num ^= BackWheelInfo.GetHashCode();
		}
		if (IsBeingImpacted)
		{
			num ^= IsBeingImpacted.GetHashCode();
		}
		if (impactedVelocity_ != null)
		{
			num ^= ImpactedVelocity.GetHashCode();
		}
		if (impactedNormal_ != null)
		{
			num ^= ImpactedNormal.GetHashCode();
		}
		if (moveMix_ != null)
		{
			num ^= MoveMix.GetHashCode();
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
		if (frontWheelInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)FrontWheelInfo);
		}
		if (backWheelInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)BackWheelInfo);
		}
		if (IsBeingImpacted)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsBeingImpacted);
		}
		if (impactedVelocity_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)ImpactedVelocity);
		}
		if (impactedNormal_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)ImpactedNormal);
		}
		if (moveMix_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)MoveMix);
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
		if (frontWheelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FrontWheelInfo);
		}
		if (backWheelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BackWheelInfo);
		}
		if (IsBeingImpacted)
		{
			num += 2;
		}
		if (impactedVelocity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ImpactedVelocity);
		}
		if (impactedNormal_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ImpactedNormal);
		}
		if (moveMix_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveMix);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorAnimInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.frontWheelInfo_ != null)
		{
			if (frontWheelInfo_ == null)
			{
				FrontWheelInfo = new MotorWheelInfo();
			}
			FrontWheelInfo.MergeFrom(other.FrontWheelInfo);
		}
		if (other.backWheelInfo_ != null)
		{
			if (backWheelInfo_ == null)
			{
				BackWheelInfo = new MotorWheelInfo();
			}
			BackWheelInfo.MergeFrom(other.BackWheelInfo);
		}
		if (other.IsBeingImpacted)
		{
			IsBeingImpacted = other.IsBeingImpacted;
		}
		if (other.impactedVelocity_ != null)
		{
			if (impactedVelocity_ == null)
			{
				ImpactedVelocity = new Vector();
			}
			ImpactedVelocity.MergeFrom(other.ImpactedVelocity);
		}
		if (other.impactedNormal_ != null)
		{
			if (impactedNormal_ == null)
			{
				ImpactedNormal = new Vector();
			}
			ImpactedNormal.MergeFrom(other.ImpactedNormal);
		}
		if (other.moveMix_ != null)
		{
			if (moveMix_ == null)
			{
				MoveMix = new Vector();
			}
			MoveMix.MergeFrom(other.MoveMix);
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
				if (frontWheelInfo_ == null)
				{
					FrontWheelInfo = new MotorWheelInfo();
				}
				input.ReadMessage((IMessage)(object)FrontWheelInfo);
				break;
			case 18u:
				if (backWheelInfo_ == null)
				{
					BackWheelInfo = new MotorWheelInfo();
				}
				input.ReadMessage((IMessage)(object)BackWheelInfo);
				break;
			case 24u:
				IsBeingImpacted = input.ReadBool();
				break;
			case 34u:
				if (impactedVelocity_ == null)
				{
					ImpactedVelocity = new Vector();
				}
				input.ReadMessage((IMessage)(object)ImpactedVelocity);
				break;
			case 42u:
				if (impactedNormal_ == null)
				{
					ImpactedNormal = new Vector();
				}
				input.ReadMessage((IMessage)(object)ImpactedNormal);
				break;
			case 50u:
				if (moveMix_ == null)
				{
					MoveMix = new Vector();
				}
				input.ReadMessage((IMessage)(object)MoveMix);
				break;
			}
		}
	}
}
