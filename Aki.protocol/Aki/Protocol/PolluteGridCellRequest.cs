using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PolluteGridCellRequest)]
public sealed class PolluteGridCellRequest : IMessage<PolluteGridCellRequest>, IMessage, IEquatable<PolluteGridCellRequest>, IDeepCloneable<PolluteGridCellRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TrapGridPlacementPbInfoFieldNumber = 2;

	private GridPlacementPbInfo trapGridPlacementPbInfo_;

	public const int IsPollutedFieldNumber = 7;

	private bool isPolluted_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridPlacementPbInfo TrapGridPlacementPbInfo
	{
		get
		{
			return trapGridPlacementPbInfo_;
		}
		set
		{
			trapGridPlacementPbInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPolluted
	{
		get
		{
			return isPolluted_;
		}
		set
		{
			isPolluted_ = value;
		}
	}

	public static PolluteGridCellRequest Create()
	{
		return new PolluteGridCellRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PolluteGridCellRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PolluteGridCellRequest(PolluteGridCellRequest other)
		: this()
	{
		trapGridPlacementPbInfo_ = ((other.trapGridPlacementPbInfo_ != null) ? other.trapGridPlacementPbInfo_.Clone() : null);
		isPolluted_ = other.isPolluted_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PolluteGridCellRequest Clone()
	{
		return new PolluteGridCellRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PolluteGridCellRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PolluteGridCellRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TrapGridPlacementPbInfo, other.TrapGridPlacementPbInfo))
		{
			return false;
		}
		if (IsPolluted != other.IsPolluted)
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
		if (trapGridPlacementPbInfo_ != null)
		{
			num ^= TrapGridPlacementPbInfo.GetHashCode();
		}
		if (IsPolluted)
		{
			num ^= IsPolluted.GetHashCode();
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
		if (trapGridPlacementPbInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TrapGridPlacementPbInfo);
		}
		if (IsPolluted)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsPolluted);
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
		if (trapGridPlacementPbInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapGridPlacementPbInfo);
		}
		if (IsPolluted)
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
	public void MergeFrom(PolluteGridCellRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.trapGridPlacementPbInfo_ != null)
		{
			if (trapGridPlacementPbInfo_ == null)
			{
				TrapGridPlacementPbInfo = new GridPlacementPbInfo();
			}
			TrapGridPlacementPbInfo.MergeFrom(other.TrapGridPlacementPbInfo);
		}
		if (other.IsPolluted)
		{
			IsPolluted = other.IsPolluted;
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
				if (trapGridPlacementPbInfo_ == null)
				{
					TrapGridPlacementPbInfo = new GridPlacementPbInfo();
				}
				input.ReadMessage((IMessage)(object)TrapGridPlacementPbInfo);
				break;
			case 56u:
				IsPolluted = input.ReadBool();
				break;
			}
		}
	}
}
