public enum ECallbackMask
{
	EndOfEvent = 1,
	Marker = 4,
	Duration = 8,
	Starvation = 32,
	MusicPlayStarted = 128,
	MusicSyncBeat = 256,
	MusicSyncBar = 512,
	MusicSyncEntry = 1024,
	MusicSyncExit = 2048,
	MusicSyncGrid = 4096,
	MusicSyncUserCue = 8192,
	MusicSyncPoint = 16384,
	MIDIEvent = 32768,
	EnableGetSourcePlayPosition = 0
}
