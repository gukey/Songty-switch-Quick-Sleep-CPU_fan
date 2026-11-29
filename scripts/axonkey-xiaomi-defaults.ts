import type { SavedSequence } from './savedSequences'

export const xiaomiDefaultSequences: SavedSequence[] = [
  { id: 'xiaomi-default-power', name: '电源键 · 全屏快捷键', sequence: 'axonkey/1\nkeys RAlt Enter\nend' },
  { id: 'xiaomi-default-voice', name: '语音键 · Alt + 空格', sequence: 'axonkey/1\nkeys Alt Space\nend' },
  { id: 'xiaomi-default-up', name: '上键 · 上一首', sequence: 'axonkey/1\nkey MediaPrevious\nend' },
  { id: 'xiaomi-default-left', name: '左键 · 上一首', sequence: 'axonkey/1\nkey MediaPrevious\nend' },
  { id: 'xiaomi-default-confirm', name: '确认键 · 播放 / 暂停', sequence: 'axonkey/1\nkey MediaPlayPause\nend' },
  { id: 'xiaomi-default-right', name: '右键 · 下一首', sequence: 'axonkey/1\nkey MediaNext\nend' },
  { id: 'xiaomi-default-down', name: '下键 · 下一首', sequence: 'axonkey/1\nkey MediaNext\nend' },
  { id: 'xiaomi-default-volumeUp', name: '音量加键 · 音量加', sequence: 'axonkey/1\nkey VolumeUp\nend' },
  { id: 'xiaomi-default-volumeDown', name: '音量减键 · 音量减', sequence: 'axonkey/1\nkey VolumeDown\nend' },
  { id: 'xiaomi-default-menu', name: '菜单键 · 静音', sequence: 'axonkey/1\nkey VolumeMute\nend' },
  { id: 'xiaomi-default-tv', name: 'TV 键 · 收藏 / 取消收藏汽水音乐', sequence: 'axonkey/1\nkeys Ctrl Alt F24\nend' },
]
