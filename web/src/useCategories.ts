import { useEffect, useState } from 'react'
import { getCategories } from './api'

export function useCategories() {
  const [categories, setCategories] = useState<string[]>([])

  useEffect(() => {
    let active = true
    getCategories()
      .then((result) => {
        if (active) setCategories(result)
      })
      .catch(() => {})
    return () => {
      active = false
    }
  }, [])

  return categories
}
