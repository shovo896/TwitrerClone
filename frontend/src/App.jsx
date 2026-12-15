import { useMemo, useState } from 'react'
import { initialTweets, trends } from './data'

const Icon = ({ children }) => <span className="icon" aria-hidden="true">{children}</span>

function Avatar({ letter, color = '#1d9bf0', small = false }) { return <span className={`avatar ${small ? 'small' : ''}`} style={{ background: color }}>{letter}</span> }

function Sidebar({ active, setActive }) {
  const items = [['⌂', 'Home'], ['⌕', 'Explore'], ['♧', 'Notifications'], ['✉', 'Messages'], ['▣', 'Bookmarks'], ['☷', 'Lists'], ['♙', 'Profile'], ['•••', 'More']]
  return <aside className="sidebar"><div className="brand">𝕏</div><nav>{items.map(([icon, label]) => <button className={active === label ? 'nav-item active' : 'nav-item'} onClick={() => setActive(label)} key={label}><Icon>{icon}</Icon><span>{label}</span></button>)}</nav><button className="tweet-button">Post</button><div className="account"><Avatar letter="S" color="#2563eb" small /><div><b>Shuvo Ahmed</b><span>@shuvo_dev</span></div><span className="more">•••</span></div></aside>
}

function Tweet({ tweet, onUpdate }) {
  const update = (field, amount = 1) => onUpdate(tweet.id, { ...tweet, [field]: tweet[field] + amount })
  return <article className="tweet"><Avatar letter={tweet.avatar} color={tweet.color} /><div className="tweet-body"><div className="tweet-meta"><b>{tweet.name}</b><span>{tweet.handle}</span><span>· {tweet.time}</span><span className="more">•••</span></div><p>{tweet.text}</p>{tweet.image && <div className="tweet-image">{tweet.image}</div>}<div className="tweet-actions"><button onClick={() => update('comments')}><Icon>◯</Icon>{tweet.comments}</button><button className={tweet.reposted ? 'selected repost' : ''} onClick={() => onUpdate(tweet.id, { ...tweet, reposted: !tweet.reposted, reposts: tweet.reposts + (tweet.reposted ? -1 : 1) })}><Icon>↻</Icon>{tweet.reposts}</button><button className={tweet.liked ? 'selected like' : ''} onClick={() => onUpdate(tweet.id, { ...tweet, liked: !tweet.liked, likes: tweet.likes + (tweet.liked ? -1 : 1) })}><Icon>{tweet.liked ? '♥' : '♡'}</Icon>{tweet.likes}</button><button><Icon>⇧</Icon></button></div></div></article>
}

function Feed() {
  const [tweets, setTweets] = useState(initialTweets)
  const [draft, setDraft] = useState('')
  const [tab, setTab] = useState('For you')
  const updateTweet = (id, next) => setTweets(current => current.map(tweet => tweet.id === id ? next : tweet))
  const post = () => { if (!draft.trim()) return; setTweets(current => [{ id: Date.now(), name: 'Shuvo Ahmed', handle: '@shuvo_dev', time: 'now', avatar: 'S', color: '#2563eb', text: draft.trim(), image: null, likes: 0, comments: 0, reposts: 0, liked: false, reposted: false }, ...current]); setDraft('') }
  return <main className="feed"><header className="feed-header"><h2>Home</h2><button aria-label="settings">⚙</button></header><div className="tabs">{['For you', 'Following'].map(item => <button className={tab === item ? 'tab active' : 'tab'} onClick={() => setTab(item)} key={item}>{item}</button>)}</div><section className="composer"><Avatar letter="S" color="#2563eb" /><div className="composer-content"><textarea value={draft} onChange={event => setDraft(event.target.value)} placeholder="What is happening?!" maxLength="280" /><div className="composer-footer"><div className="compose-tools"><button>▧</button><button>GIF</button><button>☷</button><button>☺</button></div><button className="post-small" disabled={!draft.trim()} onClick={post}>Post</button></div></div></section>{tweets.map(tweet => <Tweet key={tweet.id} tweet={tweet} onUpdate={updateTweet} />)}</main>
}

function RightRail() { const [following, setFollowing] = useState([]); const [query, setQuery] = useState(''); const filtered = useMemo(() => trends.filter(item => item.join(' ').toLowerCase().includes(query.toLowerCase())), [query]); return <aside className="right-rail"><label className="search"><span>⌕</span><input value={query} onChange={event => setQuery(event.target.value)} placeholder="Search" /></label><section className="card"><h2>Trends for you</h2>{filtered.map(([category, title, posts]) => <div className="trend" key={title}><span>{category}</span><b>{title}</b><span>{posts} · •••</span></div>)}<button className="show-more">Show more</button></section><section className="card"><h2>Who to follow</h2>{[['React', '@reactjs', 'R', '#149eca'], ['GitHub', '@github', 'G', '#171717'], ['Vercel', '@vercel', 'V', '#111']].map(([name, handle, letter, color]) => <div className="follow" key={name}><Avatar letter={letter} color={color} small /><div><b>{name}</b><span>{handle}</span></div><button onClick={() => setFollowing(list => list.includes(name) ? list.filter(item => item !== name) : [...list, name])}>{following.includes(name) ? 'Following' : 'Follow'}</button></div>)}<button className="show-more">Show more</button></section><footer>Terms of Service&nbsp; Privacy Policy&nbsp; Cookie Policy<br />Accessibility&nbsp; Ads info&nbsp; More ···<br />© 2026 TwitterClone</footer></aside> }

export default function App() { const [active, setActive] = useState('Home'); return <div className="layout"><Sidebar active={active} setActive={setActive} /><Feed /><RightRail /></div> }
