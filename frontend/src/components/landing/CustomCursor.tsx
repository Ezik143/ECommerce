import { useEffect, useState, useRef } from 'react'
import { motion, useSpring, useMotionValue } from 'framer-motion'

export function CustomCursor() {
  const [isVisible, setIsVisible] = useState(false)
  const [isHovering, setIsHovering] = useState(false)
  const cursorX = useMotionValue(-100)
  const cursorY = useMotionValue(-100)
  const isMountedRef = useRef(true)

  const springX = useSpring(cursorX, { stiffness: 500, damping: 28 })
  const springY = useSpring(cursorY, { stiffness: 500, damping: 28 })

  useEffect(() => {
    const isTouchDevice = window.matchMedia('(hover: none)').matches
    if (isTouchDevice) return

    isMountedRef.current = true
    setIsVisible(true)
    cursorX.set(window.innerWidth / 2)
    cursorY.set(window.innerHeight / 2)

    const move = (e: MouseEvent) => {
      cursorX.set(e.clientX)
      cursorY.set(e.clientY)
    }

    const handleHoverStart = () => {
      if (isMountedRef.current) {
        setIsHovering(true)
      }
    }
    const handleHoverEnd = () => {
      if (isMountedRef.current) {
        setIsHovering(false)
      }
    }

    const setupHoverables = () => {
      const elements = Array.from(
        document.querySelectorAll<HTMLElement>('a, button, [data-cursor-hover]')
      )
      elements.forEach((el) => {
        el.addEventListener('mouseenter', handleHoverStart)
        el.addEventListener('mouseleave', handleHoverEnd)
      })
      return elements
    }

    let hoverables: HTMLElement[] = []
    const observer = new MutationObserver(() => {
      hoverables.forEach((el) => {
        el.removeEventListener('mouseenter', handleHoverStart)
        el.removeEventListener('mouseleave', handleHoverEnd)
      })
      hoverables = setupHoverables()
    })

    window.addEventListener('mousemove', move, { passive: true })
    hoverables = setupHoverables()
    observer.observe(document.body, { childList: true, subtree: true })

    return () => {
      isMountedRef.current = false
      window.removeEventListener('mousemove', move)
      hoverables.forEach((el) => {
        el.removeEventListener('mouseenter', handleHoverStart)
        el.removeEventListener('mouseleave', handleHoverEnd)
      })
      observer.disconnect()
    }
  }, [cursorX, cursorY])

  if (!isVisible) return null

  return (
    <motion.div
      className="fixed top-0 left-0 z-[200] pointer-events-none"
      style={{
        x: springX,
        y: springY,
        translateX: '-50%',
        translateY: '-50%',
      }}
    >
      <motion.div
        className="w-6 h-6 rounded-full border border-brand/60"
        animate={{
          scale: isHovering ? 2 : 1,
          backgroundColor: isHovering ? 'rgba(212,163,115,0.1)' : 'transparent',
        }}
        transition={{ duration: 0.3 }}
      />
    </motion.div>
  )
}