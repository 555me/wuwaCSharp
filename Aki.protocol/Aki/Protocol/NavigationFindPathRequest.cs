using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NavigationFindPathRequest)]
public sealed class NavigationFindPathRequest : IMessage<NavigationFindPathRequest>, IMessage, IEquatable<NavigationFindPathRequest>, IDeepCloneable<NavigationFindPathRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StartPosFieldNumber = 14;

	private Vector startPos_;

	public const int EndPosFieldNumber = 5;

	private Vector endPos_;

	public const int MapIdFieldNumber = 11;

	private int mapId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector StartPos
	{
		get
		{
			return startPos_;
		}
		set
		{
			startPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector EndPos
	{
		get
		{
			return endPos_;
		}
		set
		{
			endPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	public static NavigationFindPathRequest Create()
	{
		return new NavigationFindPathRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NavigationFindPathRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NavigationFindPathRequest(NavigationFindPathRequest other)
		: this()
	{
		startPos_ = ((other.startPos_ != null) ? other.startPos_.Clone() : null);
		endPos_ = ((other.endPos_ != null) ? other.endPos_.Clone() : null);
		mapId_ = other.mapId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NavigationFindPathRequest Clone()
	{
		return new NavigationFindPathRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NavigationFindPathRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NavigationFindPathRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(StartPos, other.StartPos))
		{
			return false;
		}
		if (!object.Equals(EndPos, other.EndPos))
		{
			return false;
		}
		if (MapId != other.MapId)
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
		if (startPos_ != null)
		{
			num ^= StartPos.GetHashCode();
		}
		if (endPos_ != null)
		{
			num ^= EndPos.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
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
		if (endPos_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)EndPos);
		}
		if (MapId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(MapId);
		}
		if (startPos_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)StartPos);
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
		if (startPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StartPos);
		}
		if (endPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndPos);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NavigationFindPathRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.startPos_ != null)
		{
			if (startPos_ == null)
			{
				StartPos = new Vector();
			}
			StartPos.MergeFrom(other.StartPos);
		}
		if (other.endPos_ != null)
		{
			if (endPos_ == null)
			{
				EndPos = new Vector();
			}
			EndPos.MergeFrom(other.EndPos);
		}
		if (other.MapId != 0)
		{
			MapId = other.MapId;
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
			case 42u:
				if (endPos_ == null)
				{
					EndPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)EndPos);
				break;
			case 88u:
				MapId = input.ReadInt32();
				break;
			case 114u:
				if (startPos_ == null)
				{
					StartPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)StartPos);
				break;
			}
		}
	}
}
