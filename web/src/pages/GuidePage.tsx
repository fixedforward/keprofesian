import { useTexts } from '../i18n/useLanguage'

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
                      {required && <span className="example-badge">{texts.guide.example.required}</span>}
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

export function GuidePage() {
  const texts = useTexts()
  const { sections, example } = texts.guide

  return (
    <section>
      <h2>{texts.guide.title}</h2>
      <p className="muted">{texts.guide.intro}</p>

      <nav className="guide-contents" aria-label={texts.guide.contents}>
        <ol>
          {[...sections, example].map((part) => (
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
          <ol className="guide-steps">
            {section.steps.map((step) => (
              <li key={step}>
                <RichText text={step} />
              </li>
            ))}
          </ol>
        </article>
      ))}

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
    </section>
  )
}
