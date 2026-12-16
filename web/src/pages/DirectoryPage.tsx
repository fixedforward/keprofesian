import { useEffect, useState } from 'react'
import { searchProfiles } from '../api'
import type { ProfileCard } from '../api'
import { categoryText, useTexts } from '../i18n/useLanguage'
import { useCategories } from '../useCategories'

const searchDelayMs = 250

function initials(name: string) {
  return name
    .split(/\s+/)
    .filter((word) => word !== '')
    .slice(0, 2)
    .map((word) => word[0].toUpperCase())
    .join('')
}

function isWebLink(url: string) {
  return /^https?:\/\//i.test(url)
}

function ProfileCardView({ profile }: { profile: ProfileCard }) {
  const texts = useTexts()
  const links = profile.links.filter((link) => isWebLink(link.url))

  return (
    <article className="card">
      <div className="card-head">
        <div className="initials">{initials(profile.name)}</div>
        <span className="tag">{categoryText(texts, profile.businessField)}</span>
      </div>
      <h3>{profile.name}</h3>
      {profile.company && <p className="company">{profile.company}</p>}
      {profile.jobTitle && <p>{profile.jobTitle}</p>}
      {profile.address && <p className="muted">{profile.address}</p>}
      <p>{profile.phone}</p>
      {profile.email && <p>{profile.email}</p>}
      {profile.certification && <p className="muted">{texts.directory.certification(profile.certification)}</p>}
      {profile.hobby && <p className="muted">{texts.directory.hobby(profile.hobby)}</p>}
      {links.length > 0 && (
        <p className="links">
          {links.map((link) => (
            <a key={`${link.label}|${link.url}`} href={link.url} target="_blank" rel="noopener noreferrer">
              {link.label || link.url}
            </a>
          ))}
        </p>
      )}
    </article>
  )
}

export function DirectoryPage() {
  const texts = useTexts()
  const categories = useCategories()
  const [query, setQuery] = useState('')
  const [searchTerm, setSearchTerm] = useState('')
  const [category, setCategory] = useState('')
  const [profiles, setProfiles] = useState<ProfileCard[] | null>(null)
  const [failed, setFailed] = useState(false)

  useEffect(() => {
    const timer = setTimeout(() => setSearchTerm(query), searchDelayMs)
    return () => clearTimeout(timer)
  }, [query])

  useEffect(() => {
    let active = true
    searchProfiles(searchTerm, category)
      .then((result) => {
        if (!active) return
        setProfiles(result)
        setFailed(false)
      })
      .catch(() => {
        if (active) setFailed(true)
      })
    return () => {
      active = false
    }
  }, [searchTerm, category])

  return (
    <section>
      <h2>{texts.directory.title}</h2>
      <div className="toolbar">
        <input
          type="search"
          aria-label={texts.directory.search}
          placeholder={texts.directory.searchPlaceholder}
          value={query}
          onChange={(event) => setQuery(event.target.value)}
        />
        <select aria-label={texts.directory.category} value={category} onChange={(event) => setCategory(event.target.value)}>
          <option value="">{texts.directory.allCategories}</option>
          {categories.map((name) => (
            <option key={name} value={name}>
              {categoryText(texts, name)}
            </option>
          ))}
        </select>
      </div>
      {failed && <p role="alert" className="alert alert-error">{texts.genericError}</p>}
      {profiles !== null && profiles.length === 0 && !failed && <p className="muted">{texts.noProfiles}</p>}
      {profiles !== null && profiles.length > 0 && (
        <div className="grid">
          {profiles.map((profile) => (
            <ProfileCardView key={profile.id} profile={profile} />
          ))}
        </div>
      )}
    </section>
  )
}
