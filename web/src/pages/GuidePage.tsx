import { useTexts } from '../i18n/useLanguage'
import type { Texts } from '../i18n/id'

const exampleColumns = ['A', 'B', 'C', 'D', 'E']
const exampleHeaderRow = 3
const exampleRequiredHeaders = ['Nama Lengkap', 'No.Contact']
const exampleRows: string[][] = [
  ['GPIB Database Jemaat 2026', '', '', '', ''],
  ['', '', '', '', ''],
  ['No', 'Nama Lengkap', 'No.Contact', 'Pekerjaan', 'Hobby'],
  ['1', 'Budi Santoso', '0812-3456-7890', 'Guru', 'Sepak bola'],
  ['2', 'Maria Wijaya', '+62 813 1111 2222', 'Dokter gigi', 'Memasak'],
  ['3', 'Yohanes Pratama', '85712345678', 'Arsitek', '-'],
]

function RichText({ text }: { text: string }) {
  return text.split('**').map((part, index) => (index % 2 === 1 ? <strong key={index}>{part}</strong> : part))
}

function ExampleSheet() {
  const texts = useTexts()

  return (
    <div className="table-wrap example-wrap">
      <table className="example-sheet">
        <thead>
          <tr>
            <th></th>
            {exampleColumns.map((column) => (
              <th key={column}>{column}</th>
            ))}
          </tr>
        </thead>
        <tbody>
          {exampleRows.map((row, rowIndex) => {
            const rowNumber = rowIndex + 1
            const isHeader = rowNumber === exampleHeaderRow
            return (
              <tr key={rowNumber} className={isHeader ? 'example-header' : undefined}>
                <th>{rowNumber}</th>
                {row.map((cell, cellIndex) => {
                  const required = isHeader && exampleRequiredHeaders.includes(cell)
                  return (
                    <td key={cellIndex} className={required ? 'example-required' : undefined}>
                      {cell}
                      {required && <span className="example-badge">{texts.adminGuide.example.required}</span>}
                    </td>
                  )
                })}
              </tr>
            )
          })}
        </tbody>
      </table>
    </div>
  )
}

interface GuideContent {
  title: string
  intro: string
  sections: Texts['guide']['sections']
  example?: Texts['adminGuide']['example']
}

export function GuidePage({ variant = 'member' }: { variant?: 'member' | 'admin' }) {
  const texts = useTexts()
  const guide: GuideContent = variant === 'admin' ? texts.adminGuide : texts.guide
  const { sections, example } = guide

  return (
    <section>
      <h2>{guide.title}</h2>
      <p className="muted">{guide.intro}</p>

      <nav className="guide-contents" aria-label={texts.guide.contents}>
        <ol>
          {(example ? [...sections, example] : sections).map((part) => (
            <li key={part.id}>
              <a href={`#${part.id}`}>{part.title}</a>
            </li>
          ))}
        </ol>
      </nav>

      {sections.map((section) => (
        <article key={section.id} id={section.id} className="guide-section">
          <h3>{section.title}</h3>
          {section.tip && (
            <p className="guide-tip">
              <strong>{texts.guide.tip}:</strong> {section.tip}
            </p>
          )}
          {section.actors && (
            <div className="actor-grid">
              {section.actors.map((actor) => (
                <div key={actor.name} className="actor-card">
                  <h4>{actor.name}</h4>
                  <dl>
                    {actor.facts.map((fact) => (
                      <div key={fact.label}>
                        <dt>{fact.label}</dt>
                        <dd>
                          <RichText text={fact.text} />
                        </dd>
                      </div>
                    ))}
                  </dl>
                </div>
              ))}
            </div>
          )}
          {section.flow && (
            <ol className="guide-flow" aria-label={texts.guide.flow}>
              {section.flow.map((step) => (
                <li key={step.text} className={`flow-step flow-${step.kind ?? 'action'}`}>
                  <div className="flow-box">
                    <RichText text={step.text} />
                  </div>
                  {step.kind === 'check' && (
                    <div className="flow-branches">
                      <span className="flow-yes">{texts.guide.yes} ↓</span>
                      {step.no && (
                        <span className="flow-no">
                          <strong>{texts.guide.no} →</strong> <RichText text={step.no} />
                        </span>
                      )}
                    </div>
                  )}
                </li>
              ))}
            </ol>
          )}
          <ol className="guide-steps">
            {section.steps.map((step) => (
              <li key={step}>
                <RichText text={step} />
              </li>
            ))}
          </ol>
        </article>
      ))}

      {example && (
        <article id={example.id} className="guide-section">
          <h3>{example.title}</h3>
          <p>{example.intro}</p>
          <ExampleSheet />
          <ul className="guide-steps">
            {example.notes.map((note) => (
              <li key={note}>
                <RichText text={note} />
              </li>
            ))}
          </ul>
        </article>
      )}
    </section>
  )
}
