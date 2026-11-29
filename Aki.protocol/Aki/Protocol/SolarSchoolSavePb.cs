using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolSavePb : IMessage<SolarSchoolSavePb>, IMessage, IEquatable<SolarSchoolSavePb>, IDeepCloneable<SolarSchoolSavePb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PreviewFieldNumber = 1;

	private SolarSchoolSavePreviewPb preview_;

	public const int ActivityIdFieldNumber = 2;

	private int activityId_;

	public const int GameFieldNumber = 3;

	private SolarSchoolSaveGamePb game_;

	public const int VersionFieldNumber = 4;

	private int version_;

	public const int TraceIdFieldNumber = 5;

	private int traceId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSavePreviewPb Preview
	{
		get
		{
			return preview_;
		}
		set
		{
			preview_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSaveGamePb Game
	{
		get
		{
			return game_;
		}
		set
		{
			game_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TraceId
	{
		get
		{
			return traceId_;
		}
		set
		{
			traceId_ = value;
		}
	}

	public static SolarSchoolSavePb Create()
	{
		return new SolarSchoolSavePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSavePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSavePb(SolarSchoolSavePb other)
		: this()
	{
		preview_ = ((other.preview_ != null) ? other.preview_.Clone() : null);
		activityId_ = other.activityId_;
		game_ = ((other.game_ != null) ? other.game_.Clone() : null);
		version_ = other.version_;
		traceId_ = other.traceId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSavePb Clone()
	{
		return new SolarSchoolSavePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolSavePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolSavePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Preview, other.Preview))
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!object.Equals(Game, other.Game))
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (TraceId != other.TraceId)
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
		if (preview_ != null)
		{
			num ^= Preview.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (game_ != null)
		{
			num ^= Game.GetHashCode();
		}
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (TraceId != 0)
		{
			num ^= TraceId.GetHashCode();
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
		if (preview_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Preview);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ActivityId);
		}
		if (game_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Game);
		}
		if (Version != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Version);
		}
		if (TraceId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(TraceId);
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
		if (preview_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Preview);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (game_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Game);
		}
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (TraceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TraceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolSavePb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.preview_ != null)
		{
			if (preview_ == null)
			{
				Preview = new SolarSchoolSavePreviewPb();
			}
			Preview.MergeFrom(other.Preview);
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.game_ != null)
		{
			if (game_ == null)
			{
				Game = new SolarSchoolSaveGamePb();
			}
			Game.MergeFrom(other.Game);
		}
		if (other.Version != 0)
		{
			Version = other.Version;
		}
		if (other.TraceId != 0)
		{
			TraceId = other.TraceId;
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
				if (preview_ == null)
				{
					Preview = new SolarSchoolSavePreviewPb();
				}
				input.ReadMessage((IMessage)(object)Preview);
				break;
			case 16u:
				ActivityId = input.ReadInt32();
				break;
			case 26u:
				if (game_ == null)
				{
					Game = new SolarSchoolSaveGamePb();
				}
				input.ReadMessage((IMessage)(object)Game);
				break;
			case 32u:
				Version = input.ReadInt32();
				break;
			case 40u:
				TraceId = input.ReadInt32();
				break;
			}
		}
	}
}
