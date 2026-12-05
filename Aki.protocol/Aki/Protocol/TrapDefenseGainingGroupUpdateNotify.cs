using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseGainingGroupUpdateNotify)]
public sealed class TrapDefenseGainingGroupUpdateNotify : IMessage<TrapDefenseGainingGroupUpdateNotify>, IMessage, IEquatable<TrapDefenseGainingGroupUpdateNotify>, IDeepCloneable<TrapDefenseGainingGroupUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GainingGroupInfoFieldNumber = 15;

	private TrapDefenseGainingInfo gainingGroupInfo_;

	public const int ReasonFieldNumber = 4;

	private TrapDefenseGainingUpdateReason reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseGainingInfo GainingGroupInfo
	{
		get
		{
			return gainingGroupInfo_;
		}
		set
		{
			gainingGroupInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseGainingUpdateReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static TrapDefenseGainingGroupUpdateNotify Create()
	{
		return new TrapDefenseGainingGroupUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseGainingGroupUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseGainingGroupUpdateNotify(TrapDefenseGainingGroupUpdateNotify other)
		: this()
	{
		gainingGroupInfo_ = ((other.gainingGroupInfo_ != null) ? other.gainingGroupInfo_.Clone() : null);
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseGainingGroupUpdateNotify Clone()
	{
		return new TrapDefenseGainingGroupUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseGainingGroupUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseGainingGroupUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GainingGroupInfo, other.GainingGroupInfo))
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (gainingGroupInfo_ != null)
		{
			num ^= GainingGroupInfo.GetHashCode();
		}
		if (Reason != TrapDefenseGainingUpdateReason.GmaddGroup)
		{
			num ^= Reason.GetHashCode();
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
		if (Reason != TrapDefenseGainingUpdateReason.GmaddGroup)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Reason);
		}
		if (gainingGroupInfo_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)GainingGroupInfo);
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
		if (gainingGroupInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GainingGroupInfo);
		}
		if (Reason != TrapDefenseGainingUpdateReason.GmaddGroup)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseGainingGroupUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gainingGroupInfo_ != null)
		{
			if (gainingGroupInfo_ == null)
			{
				GainingGroupInfo = new TrapDefenseGainingInfo();
			}
			GainingGroupInfo.MergeFrom(other.GainingGroupInfo);
		}
		if (other.Reason != TrapDefenseGainingUpdateReason.GmaddGroup)
		{
			Reason = other.Reason;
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
			case 32u:
				Reason = (TrapDefenseGainingUpdateReason)input.ReadEnum();
				break;
			case 122u:
				if (gainingGroupInfo_ == null)
				{
					GainingGroupInfo = new TrapDefenseGainingInfo();
				}
				input.ReadMessage((IMessage)(object)GainingGroupInfo);
				break;
			}
		}
	}
}
