using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaStuntUnlockNotify)]
public sealed class MechaStuntUnlockNotify : IMessage<MechaStuntUnlockNotify>, IMessage, IEquatable<MechaStuntUnlockNotify>, IDeepCloneable<MechaStuntUnlockNotify>, IBufferMessage
{
	public enum UnlockOneofCase
	{
		None = 0,
		FreeStunt = 5,
		DynamicStunt = 1
	}

	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 8;

	private int modelId_;

	public const int FreeStuntFieldNumber = 5;

	public const int DynamicStuntFieldNumber = 1;

	private object unlock_;

	private UnlockOneofCase unlockCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaFreeStuntUnlockPb FreeStunt
	{
		get
		{
			if (unlockCase_ != UnlockOneofCase.FreeStunt)
			{
				return null;
			}
			return (MechaFreeStuntUnlockPb)unlock_;
		}
		set
		{
			unlock_ = value;
			unlockCase_ = ((value != null) ? UnlockOneofCase.FreeStunt : UnlockOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDynamicStuntUnlockPb DynamicStunt
	{
		get
		{
			if (unlockCase_ != UnlockOneofCase.DynamicStunt)
			{
				return null;
			}
			return (MechaDynamicStuntUnlockPb)unlock_;
		}
		set
		{
			unlock_ = value;
			unlockCase_ = ((value != null) ? UnlockOneofCase.DynamicStunt : UnlockOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockOneofCase UnlockCase => unlockCase_;

	public static MechaStuntUnlockNotify Create()
	{
		return new MechaStuntUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaStuntUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaStuntUnlockNotify(MechaStuntUnlockNotify other)
		: this()
	{
		modelId_ = other.modelId_;
		switch (other.UnlockCase)
		{
		case UnlockOneofCase.FreeStunt:
			FreeStunt = other.FreeStunt.Clone();
			break;
		case UnlockOneofCase.DynamicStunt:
			DynamicStunt = other.DynamicStunt.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaStuntUnlockNotify Clone()
	{
		return new MechaStuntUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnlock()
	{
		unlockCase_ = UnlockOneofCase.None;
		unlock_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaStuntUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaStuntUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelId != other.ModelId)
		{
			return false;
		}
		if (!object.Equals(FreeStunt, other.FreeStunt))
		{
			return false;
		}
		if (!object.Equals(DynamicStunt, other.DynamicStunt))
		{
			return false;
		}
		if (UnlockCase != other.UnlockCase)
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
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (unlockCase_ == UnlockOneofCase.FreeStunt)
		{
			num ^= FreeStunt.GetHashCode();
		}
		if (unlockCase_ == UnlockOneofCase.DynamicStunt)
		{
			num ^= DynamicStunt.GetHashCode();
		}
		num ^= (int)unlockCase_;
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
		if (unlockCase_ == UnlockOneofCase.DynamicStunt)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)DynamicStunt);
		}
		if (unlockCase_ == UnlockOneofCase.FreeStunt)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)FreeStunt);
		}
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ModelId);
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
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (unlockCase_ == UnlockOneofCase.FreeStunt)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FreeStunt);
		}
		if (unlockCase_ == UnlockOneofCase.DynamicStunt)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DynamicStunt);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaStuntUnlockNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ModelId != 0)
		{
			ModelId = other.ModelId;
		}
		switch (other.UnlockCase)
		{
		case UnlockOneofCase.FreeStunt:
			if (FreeStunt == null)
			{
				FreeStunt = new MechaFreeStuntUnlockPb();
			}
			FreeStunt.MergeFrom(other.FreeStunt);
			break;
		case UnlockOneofCase.DynamicStunt:
			if (DynamicStunt == null)
			{
				DynamicStunt = new MechaDynamicStuntUnlockPb();
			}
			DynamicStunt.MergeFrom(other.DynamicStunt);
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
				MechaDynamicStuntUnlockPb mechaDynamicStuntUnlockPb = new MechaDynamicStuntUnlockPb();
				if (unlockCase_ == UnlockOneofCase.DynamicStunt)
				{
					mechaDynamicStuntUnlockPb.MergeFrom(DynamicStunt);
				}
				input.ReadMessage((IMessage)(object)mechaDynamicStuntUnlockPb);
				DynamicStunt = mechaDynamicStuntUnlockPb;
				break;
			}
			case 42u:
			{
				MechaFreeStuntUnlockPb mechaFreeStuntUnlockPb = new MechaFreeStuntUnlockPb();
				if (unlockCase_ == UnlockOneofCase.FreeStunt)
				{
					mechaFreeStuntUnlockPb.MergeFrom(FreeStunt);
				}
				input.ReadMessage((IMessage)(object)mechaFreeStuntUnlockPb);
				FreeStunt = mechaFreeStuntUnlockPb;
				break;
			}
			case 64u:
				ModelId = input.ReadInt32();
				break;
			}
		}
	}
}
